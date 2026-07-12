using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using WarehouseManagement.AgvTasks.Dto;
using static WarehouseManagement.AgvTasks.Dto.Resultfree4free6serialDto;

namespace WarehouseManagement.AgvTasks
{
    /// <summary>
    /// 本地 U8 网关 Storage 相关代理（Swagger 调试）
    /// </summary>
    public interface IU8StorageAppService : IApplicationService
    {
        Task<DataItem> GetFree4Free6SerialAsync(GetFree4Free6SerialInput input);
    }
}
