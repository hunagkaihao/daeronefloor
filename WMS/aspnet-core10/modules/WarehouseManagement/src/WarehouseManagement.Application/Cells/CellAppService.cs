using WarehouseManagement.Cells.Dto;
using WarehouseManagement.Permissions;
using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.Cells;
using System.Net.Http;
using Lion.AbpPro.Extension.Customs.Http;

namespace WarehouseManagement.Cells
{
    [Authorize(WarehouseManagementPermissions.CellManagement.Default)]
    public class CellAppService : WarehouseManagementAppService,
         ICellAppService //implement the ICellAppService
    {
        //private readonly IRepository<Cell, Guid> _cellRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly ICellRepository _cellRepository;
        private readonly CellManager _cellManagement;
        //private readonly IHttpClientFactory _httpClientFactory;
        public CellAppService(ICellRepository cellRepository,
            CellManager cellManagement)
        {
            _cellRepository = cellRepository;
            _cellManagement = cellManagement;
            //_cellManager = cellManager;
            //GetPolicyName = CellStorePermissions.Cells.Default;
            //GetListPolicyName = CellStorePermissions.Cells.Default;
            //CreatePolicyName = CellStorePermissions.Cells.Create;
            //UpdatePolicyName = CellStorePermissions.Cells.Edit;
            //DeletePolicyName = CellStorePermissions.Cells.Delete;
            //_httpClientFactory = httpClientFactory;
        }
        [Authorize(WarehouseManagementPermissions.CellManagement.Create)]
        public async Task<CellDto> CreateAsync(CreateCellDto input)
        {
            //var cellEntity = base.ObjectMapper.Map<CreateCellDto, Cell>(input);
            //var cell=  await _cellRepository.InsertAsync(cellEntity);
            var cell = await _cellManagement.CreateAsync(input.CellCode,input.CellType,input.CellName,input.WarehouseId);
            return  base.ObjectMapper.Map<Cell, CellDto>(cell);
        }
        [AllowAnonymous]
        public async Task<CellDto> CustomCreateAsync(CustomCreateCellDto input)
        {
            //var cellEntity = base.ObjectMapper.Map<CreateCellDto, Cell>(input);
            //var cell=  await _cellRepository.InsertAsync(cellEntity);
            var cell = await _cellManagement.CustomCreateAsync(input.CellCode, input.CellType, input.CellName
                , input.CellGroup, input.Cell_z, input.Cell_x, input.Cell_y, input.CellStorageType, input.DeviceCode
                , input.CustomCode, input.CellModel, input.WarehouseId);
            return base.ObjectMapper.Map<Cell, CellDto>(cell);
        }
        [Authorize(WarehouseManagementPermissions.CellManagement.Create)]
        public async Task<CellDto> CreateStationAsync(CreateStationDto input)
        {
            //var cellEntity = base.ObjectMapper.Map<CreateCellDto, Cell>(input);
            //var cell=  await _cellRepository.InsertAsync(cellEntity);
            var cell = await _cellManagement.CreateAsync(input.CellCode, input.CellType, input.CellName,input.WarehouseId);
            return base.ObjectMapper.Map<Cell, CellDto>(cell);
        }        
        [Authorize(WarehouseManagementPermissions.CellManagement.Create)]
        public async Task<CellDto> GetByCodeAsync(CreateCellDto input)
        {
            //var cellEntity = base.ObjectMapper.Map<CreateCellDto, Cell>(input);
            //var cell=  await _cellRepository.InsertAsync(cellEntity);
            var cell = await _cellManagement.GetByCodeAsync(input.CellCode,true);
            if (cell == null)
            {
                throw new UserFriendlyException(message: "库位不存在或不可用");
            }
            return base.ObjectMapper.Map<Cell, CellDto>(cell);
        }
        public async Task<CellPageResultDto> GetPagingListAsync(PagingCellListInput input)
        {

            // 通过access token 获取用户信息
            //Dictionary<string, string> headers = new Dictionary<string, string>
            //    { { "Authorization", $"Bearer {accessToken}" } };
            //var response =
            //    await _httpClientFactory.PostAsync<PagingCellListInput, PagedResultDto<CellDto>>("agv", "http://localhost:44315/Cells/stationpage", new PagingCellListInput() { PageIndex=1,PageSize=10});


            var result = new CellPageResultDto();
            // 与 CTU 空闲货架分配口径一致：91 排等生产工位由类型排除，92、93 排为输送线及备料点。
            result.AvailableRackCount = await _cellRepository.CountAsync(cell =>
                cell.CellType == CellType.CTUCell
                && cell.CellStatus == CellStatus.Nohave
                && cell.RunStatus == CellRunStatus.Enable
                && cell.Cell_z != 92 && cell.Cell_z != 93
                && (input.WarehouseId == 0 || cell.WarehouseId == input.WarehouseId));
            // 按物理排号区分来料和热处理区域，兼容普通货架与 CTU 货架，不受列表筛选或分页影响。
            var availableRackCells = (await _cellRepository.GetQueryableAsync()).Where(cell =>
                (cell.CellType == CellType.Cell || cell.CellType == CellType.CTUCell)
                && cell.CellStatus == CellStatus.Nohave
                && cell.RunStatus == CellRunStatus.Enable
                && (input.WarehouseId == 0 || cell.WarehouseId == input.WarehouseId));
            result.IncomingAvailableRackCount = await _cellRepository.AsyncExecuter.CountAsync(
                availableRackCells.Where(cell => cell.Cell_z >= 1 && cell.Cell_z <= 8));
            result.HeatTreatmentAvailableRackCount = await _cellRepository.AsyncExecuter.CountAsync(
                availableRackCells.Where(cell => cell.Cell_z >= 9 && cell.Cell_z <= 15));
            var totalCount = await _cellRepository.GetPagingCountAsync(input.Filter, input.WarehouseId, input.CellType, input.CellCode);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _cellRepository.GetPagingListAsync(input.Filter, input.WarehouseId, input.CellType, input.CellCode, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<Cell>, List<CellDto>>(entities);

            return result;
        }


        public async Task<ListResultDto<CellDto>> GetCellListByZAsync(PagingCellListInput input)
        {
            var result = new ListResultDto<CellDto>();
            var entities = await _cellRepository.GetCellListByZAsync(input.CellZ, false);
            result.Items = ObjectMapper.Map<List<Cell>, List<CellDto>>(entities);

            return result;
        }
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(WarehouseManagementPermissions.CellManagement.Update)]
        public virtual async Task<CellDto> UpdateAsync(UpdateCellDto input)
        {
            var cell= await _cellManagement.UpdateAsync(input.Id,input.CellCode,input.CellType, input.CellName,input.WarehouseId);
            return base.ObjectMapper.Map<Cell, CellDto>(cell);
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        [Authorize(WarehouseManagementPermissions.CellManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _cellManagement.DeleteAsync(input.Id);
            //await _cellRepository.DeleteAsync(input.Id);
        }

        /// <summary>
        /// 获取所有库位
        /// </summary>
        /// <returns></returns>
        public async Task<ListResultDto<CellDto>> AllListAsync()
        {
            List<Cell> source =
                await _cellRepository.GetListAsync()
                    .ConfigureAwait(continueOnCapturedContext: false);
            return new ListResultDto<CellDto>(
                base.ObjectMapper.Map<List<Cell>, List<CellDto>>(source));
        }

        [Authorize(WarehouseManagementPermissions.CellManagement.Update)]
        public async Task<CellDto> UpdateRunStatusByCodeAsync(UpdateCellRunStatusByCodeDto input)
        {
            var cell = await _cellManagement.UpdateRunStatusByCodeAsync(input.CellCode, input.RunStatus);
            return base.ObjectMapper.Map<Cell, CellDto>(cell);
        }

    }
}
