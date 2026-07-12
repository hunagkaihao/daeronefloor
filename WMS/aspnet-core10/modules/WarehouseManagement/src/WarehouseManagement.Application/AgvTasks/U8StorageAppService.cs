using System.Threading.Tasks;
using WarehouseManagement.AgvTasks.Dto;
using static WarehouseManagement.AgvTasks.Dto.Resultfree4free6serialDto;

namespace WarehouseManagement.AgvTasks
{
    public class U8StorageAppService : WarehouseManagementAppService, IU8StorageAppService
    {
        private readonly YongYouApiManager _yongYouApiManager;

        public U8StorageAppService(YongYouApiManager yongYouApiManager)
        {
            _yongYouApiManager = yongYouApiManager;
        }

        public virtual async Task<DataItem> GetFree4Free6SerialAsync(GetFree4Free6SerialInput input)
        {
            input ??= new GetFree4Free6SerialInput();
            return await _yongYouApiManager.Gefree4free6serialAsync(
                input.CWhCode,
                input.CinvCode,
                input.CBatch,
                input.Suppliers);
        }
    }
}
