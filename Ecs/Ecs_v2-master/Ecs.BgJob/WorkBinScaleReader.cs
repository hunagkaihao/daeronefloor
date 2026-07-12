using Shared.Config;
using Shared.Logger.ILogger;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace Ecs.BgJob
{
    /// <summary>
    /// 下层称重 TCP 读数：多后台同时调用时串行访问，避免多连接争抢同一台称重设备。
    /// </summary>
    internal static class WorkBinScaleReader
    {
        private static readonly SemaphoreSlim ScaleAccess = new(1, 1);

        /// <summary>称重位视为无货的上限（kg），小于等于此值才允许继续后续流程。</summary>
        public const double WeighPositionEmptyThresholdKg = 30.0;

        /// <summary>
        /// 持续尝试直到读到有效重量（与原 StationWorkBinJob.GetWeight 行为一致）。
        /// </summary>
        public static async Task<double> ReadWeightAsync(ILog logger, CancellationToken cancellationToken = default)
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await ScaleAccess.WaitAsync(cancellationToken).ConfigureAwait(false);
                double? v;
                try
                {
                    v = await TryReadWeightOnceAsync(logger).ConfigureAwait(false);
                }
                finally
                {
                    ScaleAccess.Release();
                }

                if (v.HasValue)
                    return v.Value;

                logger.Info("称重读取失败，1秒后重试", typeof(WorkBinScaleReader).FullName);
                await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>单次尝试读取当前重量；失败返回 null。</summary>
        public static async Task<double?> TryReadWeightSnapshotAsync(ILog logger, CancellationToken cancellationToken = default)
        {
            await ScaleAccess.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return await TryReadWeightOnceAsync(logger).ConfigureAwait(false);
            }
            finally
            {
                ScaleAccess.Release();
            }
        }

        /// <summary>
        /// 每 5 秒读一次称重，重量大于 <see cref="WeighPositionEmptyThresholdKg"/> 时阻塞，直至称重位清空或取消。
        /// </summary>
        public static async Task WaitUntilWeighPositionEmptyAsync(
            ILog logger,
            CancellationToken cancellationToken,
            Action<string> setStationInfo,
            string stepNameForLog,
            string? callerOwner)
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var w = await TryReadWeightSnapshotAsync(logger, cancellationToken).ConfigureAwait(false);
                if (!w.HasValue)
                {
                    const string msg = "读取称重位重量失败，5秒后重试";
                    setStationInfo(msg);
                    logger.Info($"{stepNameForLog}: {msg}", callerOwner);
                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},{msg}");
                    await Task.Delay(5000, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                if (w.Value <= WeighPositionEmptyThresholdKg)
                    return;

                string busyMsg = $"称重位有货(当前重量{w.Value:F1})，等待清空后再创建单向搬运任务";
                setStationInfo(busyMsg);
                logger.Info($"{stepNameForLog}: {busyMsg}", callerOwner);
                Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},{busyMsg}");
                await Task.Delay(5000, cancellationToken).ConfigureAwait(false);
            }
        }

        private static async Task<double?> TryReadWeightOnceAsync(ILog logger)
        {
            string deviceIP = Settings.ConfigData.WeightSvrIP;
            int devicePort = Settings.ConfigData.WeightSvrPort;
            if (!IPAddress.TryParse(deviceIP, out IPAddress? ipAddress))
            {
                logger.Error($"WorkBinScaleReader：称重服务器IP({deviceIP})格式不正确", typeof(WorkBinScaleReader).FullName);
                return null;
            }

            var ipe = new IPEndPoint(ipAddress, devicePort);
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket = CreateAndConnectSocket(ipe);
                if (!socket.Connected)
                {
                    logger.Info("WorkBinScaleReader：连接称重设备失败。", typeof(WorkBinScaleReader).FullName);
                    return null;
                }

                byte[] cmd = new byte[14];
                cmd[0] = 0x01;
                cmd[1] = 0x03;
                cmd[2] = 0x03;
                cmd[3] = 0xE8;
                cmd[4] = 0x00;
                cmd[5] = 0x02;
                cmd[6] = 0x44;
                cmd[7] = 0x7B;

                byte[]? bytes = null;
                try
                {
                    await Task.Delay(500).ConfigureAwait(false);
                    socket.Send(cmd);
                    bytes = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                    if (bytes == null || bytes.Length == 0)
                        return null;
                    await Task.Delay(200).ConfigureAwait(false);
                }
                catch
                {
                    try { socket.Close(); } catch { /* ignore */ }
                    return null;
                }

                await Task.Delay(200).ConfigureAwait(false);
                if (bytes != null && bytes.Length >= 4)
                {
                    var lastFourBytes = new byte[4];
                    Array.Copy(bytes, bytes.Length - 6, lastFourBytes, 0, 4);
                    int decimalValue = (lastFourBytes[0] << 24) + (lastFourBytes[1] << 16) + (lastFourBytes[2] << 8) + lastFourBytes[3];
                    double finalValue = decimalValue / 1.0;
                    socket.Close();
                    Console.WriteLine("\n重量为" + finalValue);
                    return finalValue;
                }

                logger.Info("WorkBinScaleReader：应答字节长度不足", typeof(WorkBinScaleReader).FullName);
                socket.Close();
                return null;
            }
            catch (Exception ex)
            {
                try { socket.Close(); } catch { /* ignore */ }
                logger.Error($"WorkBinScaleReader：读取重量异常：{ex.Message}", typeof(WorkBinScaleReader).FullName);
                return null;
            }
        }

        private static async Task<byte[]?> ReceiveDataFromDevAsync(Socket socket, int readTimes = 300, int interval = 10)
        {
            try
            {
                await Task.Delay(interval).ConfigureAwait(false);
                int tryTimes = readTimes;
                while (socket.Available <= 0)
                {
                    await Task.Delay(interval).ConfigureAwait(false);
                    if (--tryTimes == 0)
                        break;
                }

                if (tryTimes == 0)
                    return Array.Empty<byte>();

                int size = socket.Available;
                var baData = new byte[size];
                var lstResponse = new List<byte>();
                socket.Receive(baData, 0, size, SocketFlags.None);
                lstResponse.AddRange(baData);
                await Task.Delay(5).ConfigureAwait(false);
                while (socket.Available > 0)
                {
                    size = socket.Available;
                    baData = new byte[size];
                    socket.Receive(baData, 0, size, SocketFlags.None);
                    lstResponse.AddRange(baData);
                    await Task.Delay(5).ConfigureAwait(false);
                }

                return lstResponse.ToArray();
            }
            catch
            {
                return null;
            }
        }

        private static Socket CreateAndConnectSocket(IPEndPoint ipe)
        {
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.Connect(ipe);
            }
            catch (SocketException)
            {
                socket.Close();
                throw;
            }

            return socket;
        }
    }
}
