using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Shared.Config;
using Shared.Logger.ILogger;
using Shared.Redis.IRedisCli;
using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ScannerServer.Jobs
{
    public class SZScanneJob : IHostedService, IDisposable
    {
        private readonly String ScannerStatusChannel = $"{Settings.ConfigData.SZScannerName}.Status";
        private readonly String ScannerCmdChannel = $"{Settings.ConfigData.SZScannerName}.Cmd";
        private static object locker = new object();
        private static Queue<ScannerMessage> queue = new Queue<ScannerMessage>();

        private ILog _logger;
        private IRedisClient _redisClient;

        public SZScanneJob(ILog logger, IRedisClient redisClient)
        {
            _logger = logger;
            _redisClient = redisClient;
            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForScannerSvr);
        }

        public void Dispose()
        {

        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Task t = DoWork();
            //Task t2 = DoWork2();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        private bool UpdateConnState(bool connState)
        {
            return _redisClient.SetStringValue(ScannerStatusChannel, connState.ToString());
        }

        //-从Dev异步接收数据
        private async Task<byte[]?> ReceiveDataFromDevAsync(Socket socket, int readTimes = 300, int interval = 10)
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
                if (tryTimes == 0)  //未接收到数据
                {
                    return new byte[0];
                }
                int size = socket.Available;
                byte[] baData = new byte[size];
                List<byte> lstResponse = new List<byte>();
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
            catch (Exception ex)
            {
                _logger.Error($"ScannerServer.Jobs.ScannerCommJob.ReceiveDataFromDevAsync()：从扫码枪接收数据时，发生错误：{ex.Message}");
                return null;
            }
        }


        private async Task DoWork()
        {
            //Do something
            await Task.Run(async () =>
            {
                //reids通道初始化
                UpdateConnState(true);
                _redisClient.SetStringValue(ScannerCmdChannel, "该通道用于接收扫码枪操作命令");

                //订阅操作指令
                _redisClient.Subscribe(ScannerCmdChannel, (channel, value) =>
                {
                    try
                    {
                        ScannerMessage? msg = JsonConvert.DeserializeObject<ScannerMessage>(value);
                        if (msg == null)
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但此指令无法转换识别");
                            return;
                        }
                        if (msg.Cmd != "Scan")
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但指令类型无法识别，目前只支持 Scan 指令");
                            _redisClient.SetStringValue(msg.ResponseChannel, false.ToString(), TimeSpan.FromSeconds(50));
                            return;
                        }
                        Enqueue(msg);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：{ex.Message}");
                    }
                });

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("info");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(": 上左的扫码枪通讯服务正在执行中...");

                int interval = 100;

                string deviceIP = Settings.ConfigData.SZScannerIPAddr;
                int devicePort = Settings.ConfigData.SZScannerPort;
                if (!IPAddress.TryParse(deviceIP, out IPAddress? ipAddress))
                {
                    _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：扫码枪IP({deviceIP})格式不正确，无法连接");
                    return;
                }
                IPEndPoint ipe = new IPEndPoint(ipAddress, devicePort);
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                while (true)
                {
                    ScannerMessage? msg = Dequeue();
                    if (msg == null) //无指令
                    {
                        await Task.Delay(interval).ConfigureAwait(false);
                        continue;
                    }

                    switch (msg.Cmd)
                    {
                        case "Scan": //读取称重结果指令
                            if (string.IsNullOrEmpty(msg.ResponseChannel))
                            {
                                _logger.Error($"扫码结果反馈通道没有指定");
                                await Task.Delay(interval).ConfigureAwait(false);
                                continue;
                            }
                            try
                            {
                               

                                byte[] cmd = new byte[3];
                                cmd[0] = 0x01;
                                cmd[1] = 0x54;
                                cmd[2] = 0x04;

                               /* try
                                {

                                    socket.Send(cmd);
                                    byte[]? bs = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                                    if (bs == null || bs.Length == 0) //设备没有反馈
                                        throw new Exception("breaked");
                                    await Task.Delay(200);
                                }
                                catch
                                {
                                    socket.Close();

                                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                                    socket.Connect(ipe);
                                    if (!socket.Connected)
                                    {
                                        _logger.Info("第三次扫码的时候，连接断开。");
                                        UpdateConnState(false);
                                        break;
                                    }
                                    UpdateConnState(true);
                                }*/



                                byte[]? tempBytes = null;
                                // 第二次次发送扫码命令
                                try
                                {

                                    socket.Send(cmd);
                                    // 接收第一次扫描结果（如果需要处理的话）
                                    tempBytes = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                                    if (tempBytes == null || tempBytes.Length == 0) //设备没有反馈
                                        throw new Exception("breaked");
                                    await Task.Delay(200);
                                }
                                catch
                                {

                                    socket.Close();

                                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                                    socket.Connect(ipe);
                                    if (!socket.Connected)
                                    {
                                        _logger.Info("第三次扫码的时候，连接断开。");
                                        UpdateConnState(false);
                                        break;
                                    }
                                    UpdateConnState(true);
                                }
                                await Task.Delay(500).ConfigureAwait(false);





                                // 第三次发送扫码命令
                                byte[]? bytes = null;
                                try
                                {

                                    socket.Send(cmd);
                                    // 接收第一次扫描结果（如果需要处理的话）
                                    bytes = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                                    if (tempBytes == null || tempBytes.Length == 0) //设备没有反馈
                                        throw new Exception("breaked");
                                    await Task.Delay(500);
                                }
                                catch
                                {

                                    socket.Close();

                                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                                    socket.Connect(ipe);
                                    if (!socket.Connected)
                                    {
                                        _logger.Info("第三次扫码的时候，连接断开。");
                                        UpdateConnState(false);
                                        break;
                                    }
                                    UpdateConnState(true);
                                }
                                await Task.Delay(200).ConfigureAwait(false);



                                string result = "";
                                if (bytes == null || bytes.Length == 0) //设备没有反馈
                                {
                                    if (tempBytes != null && tempBytes.Length > 0) // 如果第一次有结果，使用第一次的结果
                                    {

                                        result = Encoding.ASCII.GetString(tempBytes);
                                    }
                                }
                                else
                                {
                                    result = Encoding.ASCII.GetString(bytes);
                                }



                                if (result == "NR")
                                {
                                    _redisClient.SetStringValue(msg.ResponseChannel, "Error: 扫码枪未扫到条码", TimeSpan.FromSeconds(50));
                                    _logger.Info("Error: 扫码枪未扫到条码。");
                                }
                                else
                                {
                                    _redisClient.SetStringValue(msg.ResponseChannel, result, TimeSpan.FromSeconds(50));
                                    _logger.Info($"扫描到的托盘码为{result}");



                                    /*string[] sects = result.Split("ZDB");
                                    if (sects.Length != 2)
                                        throw new Exception($"扫描到的托盘码格式非法，非法托盘码为{result}");
                                    else
                                    {
                                        if (sects[0].Length < 8)
                                             throw new Exception($"扫描到的托盘码格式非法，非法托盘码为{result}");
                                        else if (sects[1].Length < 6)
                                             throw new Exception($"扫描到的托盘码格式非法，非法托盘码为{result}");
                                        else
                                        {
                                            sects[0] = sects[0].Substring(sects[0].Length - 8);
                                            sects[1] = sects[1].Substring(0, 6);
                                            result = sects[0] + "ZDB" + sects[1];
                                            _redisClient.SetStringValue(msg.ResponseChannel, result, TimeSpan.FromSeconds(50));
                                            _logger.Info($"扫描到的托盘码为{result}");
                                        }
                                    }*/
                                }



                                //CleanQueue();

                            }
                            catch (Exception ex)
                            {
                                //_redisClient.Publish("CSPosScanner.Cmd", JsonConvert.SerializeObject(msg));
                                //_redisClient.SetStringValue(msg.ResponseChannel, $"Error: {ex.Message}");
                                _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：向扫码枪发送扫码指令时，发生错误：{ex.Message}");
                            }
                            break;
                        default:
                            _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到无法识别的指令{msg.Cmd}");
                            break;
                    }

                    await Task.Delay(interval).ConfigureAwait(false);
                }
            });
        }

        private async Task DoWork_3()
        {
            //Do something
            await Task.Run(async () =>
            {
                //reids通道初始化
                UpdateConnState(true);
                _redisClient.SetStringValue(ScannerCmdChannel, "该通道用于接收扫码枪操作命令");

                //订阅操作指令
                _redisClient.Subscribe(ScannerCmdChannel, (channel, value) =>
                {
                    try
                    {
                        ScannerMessage? msg = JsonConvert.DeserializeObject<ScannerMessage>(value);
                        if (msg == null)
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但此指令无法转换识别");
                            return;
                        }
                        if (msg.Cmd != "Scan")
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但指令类型无法识别，目前只支持 Scan 指令");
                            _redisClient.SetStringValue(msg.ResponseChannel, false.ToString(), TimeSpan.FromSeconds(50));
                            return;
                        }
                        Enqueue(msg);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：{ex.Message}");
                    }
                });

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("info");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(": 上左的扫码枪通讯服务正在执行中...");

                int interval = 100;

                string deviceIP = Settings.ConfigData.SZScannerIPAddr;
                int devicePort = Settings.ConfigData.SZScannerPort;
                if (!IPAddress.TryParse(deviceIP, out IPAddress? ipAddress))
                {
                    _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：扫码枪IP({deviceIP})格式不正确，无法连接");
                    return;
                }
                IPEndPoint ipe = new IPEndPoint(ipAddress, devicePort);
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                while (true)
                {
                    ScannerMessage? msg = Dequeue();
                    if (msg == null) //无指令
                    {
                        await Task.Delay(interval).ConfigureAwait(false);
                        continue;
                    }

                    switch (msg.Cmd)
                    {
                        case "Scan": //读取称重结果指令
                            if (string.IsNullOrEmpty(msg.ResponseChannel))
                            {
                                _logger.Error($"扫码结果反馈通道没有指定");
                                await Task.Delay(interval).ConfigureAwait(false);
                                continue;
                            }
                            try
                            {

                                string result = "NR";
                               

                                if (result == "NR")
                                {
                                    _redisClient.SetStringValue(msg.ResponseChannel, "Error: 扫码枪未扫到条码", TimeSpan.FromSeconds(50));
                                    _logger.Info("Error: 扫码枪未扫到条码。");
                                }
                                else
                                {
                                    _redisClient.SetStringValue(msg.ResponseChannel, result, TimeSpan.FromSeconds(50));
                                    _logger.Info($"扫描到的托盘码为{result}");



                                }

                            }
                            catch (Exception ex)
                            {
                                
                                _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：向扫码枪发送扫码指令时，发生错误：{ex.Message}");
                            }
                            break;
                        default:
                            _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到无法识别的指令{msg.Cmd}");
                            break;
                    }

                    await Task.Delay(interval).ConfigureAwait(false);
                }
            });
        }
        private async Task DoWork_模拟()
        {
            //Do something
            await Task.Run(async () =>
            {
                //reids通道初始化
                UpdateConnState(true);
                _redisClient.SetStringValue(ScannerCmdChannel, "该通道用于接收扫码枪操作命令");

                //订阅操作指令
                _redisClient.Subscribe(ScannerCmdChannel, (channel, value) =>
                {
                    try
                    {
                        ScannerMessage? msg = JsonConvert.DeserializeObject<ScannerMessage>(value);
                        if (msg == null)
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但此指令无法转换识别");
                            return;
                        }
                        if (msg.Cmd != "Scan")
                        {
                            _logger.Info($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到扫码枪操作指令：{value}，但指令类型无法识别，目前只支持 Scan 指令");
                            _redisClient.SetStringValue(msg.ResponseChannel, false.ToString(), TimeSpan.FromSeconds(50));
                            return;
                        }
                        Enqueue(msg);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：{ex.Message}");
                    }
                });

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("info");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(": 托盘输送线的扫码枪通讯服务正在执行中...");

                int interval = 100;



                while (true)
                {
                    ScannerMessage? msg = Dequeue();
                    if (msg == null) //无指令
                    {
                        await Task.Delay(interval).ConfigureAwait(false);
                        continue;
                    }

                    switch (msg.Cmd)
                    {
                        case "Scan": //读取称重结果指令
                            if (string.IsNullOrEmpty(msg.ResponseChannel))
                            {
                                _logger.Error($"扫码结果反馈通道没有指定");
                                await Task.Delay(interval).ConfigureAwait(false);
                                continue;
                            }
                            try
                            {





                               



                                string result = "CS10086";
                                
                                    _redisClient.SetStringValue(msg.ResponseChannel, result, TimeSpan.FromSeconds(50));
                                 



                                  


                                //CleanQueue();

                            }
                            catch (Exception ex)
                            {
                                //_redisClient.Publish("CSPosScanner.Cmd", JsonConvert.SerializeObject(msg));
                                //_redisClient.SetStringValue(msg.ResponseChannel, $"Error: {ex.Message}");
                                _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：向扫码枪发送扫码指令时，发生错误：{ex.Message}");
                            }
                            break;
                        default:
                            _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：收到无法识别的指令{msg.Cmd}");
                            break;
                    }

                    await Task.Delay(interval).ConfigureAwait(false);
                }
            });
        }
        private async Task DoWork2()
        {
            //Do something
            await Task.Run(async () =>
            {


                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("info");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(": 扫码枪通讯服务正在执行中...");

                string deviceIP = Settings.ConfigData.ScannerOneStartIPAddr;
                int devicePort = Settings.ConfigData.ScannerOneStartPort;
                if (!IPAddress.TryParse(deviceIP, out IPAddress? ipAddress))
                {
                    _logger.Error($"ScannerServer.Jobs.ScannerCommJob.DoWork()：扫码枪IP({deviceIP})格式不正确，无法连接");
                    return;
                }
                IPEndPoint ipe = new IPEndPoint(ipAddress, devicePort);
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                while (true)
                {
                    /*
                    byte[] cmd = new byte[6];
                    cmd[0] = 0x04;
                    cmd[1] = 0xE4;
                    cmd[2] = 0x04;
                    cmd[3] = 0x00;
                    cmd[4] = 0xFF;
                    cmd[5] = 0x14;
                    */

                    byte[] cmd = new byte[3];
                    cmd[0] = 0x01;
                    cmd[1] = 0x54;
                    cmd[2] = 0x04;

                    try
                    {

                        socket.Send(cmd);
                        byte[]? bs = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                        if (bs == null || bs.Length == 0) //设备没有反馈
                            throw new Exception("breaked");
                        await Task.Delay(200);
                    }
                    catch
                    {
                        socket.Close();

                        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                        var connectResult = socket.BeginConnect(ipe, null, null);
                        bool success = connectResult.AsyncWaitHandle.WaitOne(5000, true);

                        if (success && socket.Connected)
                        {
                            UpdateConnState(true);
                        }
                        else
                        {
                            _logger.Info("连接超时或连接断开。");
                            UpdateConnState(false);
                            socket.Close();
                        }

     
                    }



                    byte[]? tempBytes = null;
                    // 第二次次发送扫码命令
                    try
                    {

                        socket.Send(cmd);
                        // 接收第一次扫描结果（如果需要处理的话）
                        tempBytes = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                        if (tempBytes == null || tempBytes.Length == 0) //设备没有反馈
                            throw new Exception("breaked");
                        await Task.Delay(200);
                    }
                    catch
                    {

                        socket.Close();

                        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        var connectResult = socket.BeginConnect(ipe, null, null);
                        bool success = connectResult.AsyncWaitHandle.WaitOne(5000, true);

                        if (success && socket.Connected)
                        {
                            UpdateConnState(true);
                        }
                        else
                        {
                            _logger.Info("连接超时或连接断开。");
                            UpdateConnState(false);
                            socket.Close();
                        }

                    }
                    await Task.Delay(200).ConfigureAwait(false);





                    // 第三次发送扫码命令
                    byte[]? bytes = null;
                    try
                    {

                        socket.Send(cmd);
                        // 接收第一次扫描结果（如果需要处理的话）
                        bytes = await ReceiveDataFromDevAsync(socket).ConfigureAwait(false);
                        if (tempBytes == null || tempBytes.Length == 0) //设备没有反馈
                            throw new Exception("breaked");
                        await Task.Delay(200);
                    }
                    catch
                    {

                        socket.Close();

                        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        var connectResult = socket.BeginConnect(ipe, null, null);
                        bool success = connectResult.AsyncWaitHandle.WaitOne(5000, true);

                        if (success && socket.Connected)
                        {
                            UpdateConnState(true);
                        }
                        else
                        {
                            _logger.Info("连接超时或连接断开。");
                            UpdateConnState(false);
                            socket.Close();
                        }


                    }
                    await Task.Delay(200).ConfigureAwait(false);



                    string result = "";
                    if (bytes == null || bytes.Length == 0) //设备没有反馈
                    {
                        if (tempBytes != null && tempBytes.Length > 0) // 如果第一次有结果，使用第一次的结果
                        {

                            result = Encoding.ASCII.GetString(tempBytes);
                        }
                    }
                    else
                    {
                        result = Encoding.ASCII.GetString(bytes);
                    }



                    //CleanQueue();
                    await Task.Delay(2000).ConfigureAwait(false);
                    continue;




                }
            });
        }

        //密集架操作消息入队列
        private static void Enqueue(ScannerMessage msg)
        {
            lock (locker)
            {
                queue.Enqueue(msg);
            }
        }

        //密集架操作消息出队列
        private static ScannerMessage? Dequeue()
        {
            lock (locker)
            {
                if (queue.Count > 0)
                    return queue.Dequeue();
                else
                    return null;
            }
        }

        //清除密集架队列消息
        private static void CleanQueue()
        {
            lock (locker)
            {
                if (queue.Count > 0)
                    queue.Clear();
            }
        }
    }
}