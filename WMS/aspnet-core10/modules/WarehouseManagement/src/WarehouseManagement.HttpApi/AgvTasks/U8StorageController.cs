using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Threading.Tasks;
using WarehouseManagement.AgvTasks.Dto;
using static WarehouseManagement.AgvTasks.Dto.Resultfree4free6serialDto;

namespace WarehouseManagement.AgvTasks
{
    [Route("U8Storage")]
    public class U8StorageController : WarehouseManagementController, IU8StorageAppService
    {
        private readonly IU8StorageAppService _u8StorageAppService;

        public U8StorageController(IU8StorageAppService u8StorageAppService)
        {
            _u8StorageAppService = u8StorageAppService;
        }

        [HttpGet("free4-free6-serial")]
        [SwaggerOperation(summary: "获取 free4/free6/serial（调用 Gefree4free6serialAsync → 本地 U8 Storage/Get）", Tags = new[] { "U8Storage" })]
        public async Task<DataItem> GetFree4Free6SerialAsync([FromQuery] GetFree4Free6SerialInput input)
        {
            return await _u8StorageAppService.GetFree4Free6SerialAsync(input);
        }
    }
}
