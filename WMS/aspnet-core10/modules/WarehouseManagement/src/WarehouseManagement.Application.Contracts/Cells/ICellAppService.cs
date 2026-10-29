using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.Cells.Dto;

namespace WarehouseManagement.Cells
{
    public interface ICellAppService : IApplicationService
    {

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellDto> CreateAsync(CreateCellDto input);
        /// <summary>
        /// 自定义创建CELL
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellDto> CustomCreateAsync(CustomCreateCellDto input);
        /// <summary>
        /// 创建工作站
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellDto> CreateStationAsync(CreateStationDto input);
        /// <summary>
        /// 根据库位编码获取库位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellDto> GetByCodeAsync(CreateCellDto input);

        //Task<CellDto> CreateStationAsync(CreateStationDto input);
        /// <summary>
        /// 分页查询库位，并返回当前仓库及来料（1–8 排）、热处理（9–15 排）区域的空闲可用货架库位数量。
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellPageResultDto> GetPagingListAsync(PagingCellListInput input);
        Task<ListResultDto<CellDto>> GetCellListByZAsync(PagingCellListInput input);
        /// <summary>
        /// 更新书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CellDto> UpdateAsync(UpdateCellDto input);

        /// <summary>
        /// 删除书籍
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        Task<ListResultDto<CellDto>> AllListAsync();

        /// <summary>
        /// 按库位编码更新运行状态（Enable / Disable）
        /// </summary>
        Task<CellDto> UpdateRunStatusByCodeAsync(UpdateCellRunStatusByCodeDto input);

    }
}
