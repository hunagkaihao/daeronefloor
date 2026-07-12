namespace Ecs.Domain.Scanners
{
    public interface IScannerService
    {
        public Task<bool> SendScannerCmdAsync(string scannerSvrNm, string dataSaveChannel);

        public Task<string?> GetScanResultAsync(string dataSaveChannel);

        public Task<bool?> GetScanSvrConnectStateAsync(string scannerSvrNm);
    }
}
