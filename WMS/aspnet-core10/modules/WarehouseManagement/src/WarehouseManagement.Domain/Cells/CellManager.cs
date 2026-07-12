using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using WarehouseManagement.Cells;
using WarehouseManagement.Goodss;
using WarehouseManagement.Shelfs;
using WarehouseManagement.Shelfs.Aggregates;

namespace WarehouseManagement.Cells
{
    public class CellManager : CellDomainService
    {
        private readonly ICellRepository _cellRepository;
        private readonly ShelfManager _shelfManager;
        //private readonly IDistributedCache<Cell> _cache;//设置缓存

        //    public CellManager(
        //ICellRepository CellRepository,
        //IDistributedCache<CellDto> cache)
        //    {
        //        _CellRepository = CellRepository;
        //        _cache = cache;
        //    }

        public CellManager(
            ICellRepository cellRepository,
            ShelfManager shelfManager)
        {
            _cellRepository = cellRepository;
            _shelfManager= shelfManager;
        }

        /// <summary>
        /// 创建字典类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<Cell> CreateAsync(string cellCode, string cellType, string cellName, int warehouseId = 0)
        {
            if (await IsExistCode(cellCode))
            {
                throw new UserFriendlyException(message: "库位编码已存在");
            }
            var entity = new Cell(cellCode, cellType, cellName, warehouseId);
            return await _cellRepository.InsertAsync(entity);
        }
        /// <summary>
        /// 自定义创建
        /// </summary>
        /// <returns></returns>
        public async Task<Cell> CustomCreateAsync(string cellCode, string cellType, string cellName, string cellGroup
            , int cell_z, int cell_x, int cell_y, string cellStorageType, string deviceCode, string customCode, string cellModel, int warehouseId = 0)
        {
            if (await IsExistCode(cellCode))
            {
                throw new UserFriendlyException(message: "库位编码已存在");
            }
            var entity = new Cell(cellCode, cellType, cellName, cellGroup, cell_z,
                cell_x, cell_y, cellStorageType, deviceCode, customCode, cellModel, warehouseId);
            return await _cellRepository.InsertAsync(entity);
        }

        public async Task DeleteAsync(int cellId)
        {
            var entity = await _cellRepository.FindByIdAsync(cellId);
            if (entity == null)
                throw new UserFriendlyException(message: "物品不存在");
            await _cellRepository.DeleteAsync(entity);
        }
        public async Task<Cell> UpdateAsync(int id, string cellCode, string cellType, string cellName, int warehouseId = 0)
        {
            var entity = await _cellRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物品不存在");
            entity.Update(cellCode, cellType, cellName, warehouseId);
            return await _cellRepository.UpdateAsync(entity);
        }

        /// <summary>
        /// 通过code获取对象
        /// </summary>
        /// <param name="cellCode"></param>
        /// <returns></returns>
        public async Task<Cell> GetByCodeAsync(string cellCode,bool checkEnable=false)
        {
            
            var cellEntity= await _cellRepository.FindByCodeAsync(cellCode);
            if (checkEnable)
            {
                if (cellEntity == null)
                {
                    return null; 
                }
                if (cellEntity.RunStatus != CellRunStatus.Enable || cellEntity.CellStatus != CellStatus.Nohave)
                {
                    return null;
                }
            }
            return cellEntity;
        }

        public async Task<Cell> GetByIdAsync(int cellId, bool checkEnable = false)
        {

            var cellEntity = await _cellRepository.FindByIdAsync(cellId);
            if (checkEnable)
            {
                if (cellEntity == null)
                {
                    return null;
                }
                if (cellEntity.RunStatus != CellRunStatus.Enable || cellEntity.CellStatus != CellStatus.Nohave)
                {
                    return null;
                }
            }
            return cellEntity;
        }
        public async Task<List<Cell>> GetListByIdsAsync(List<int> cellIds)
        {
            return await _cellRepository.GetListAsync(f => cellIds.Contains(f.Id));
        }
        

        public async Task<Cell> UpdateShelfAsync(string cellCode)
        {
            var cell= await _cellRepository.FindByCodeAsync(cellCode);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            cell.SetCellStatus(CellStatus.Have.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }

        public async Task SetSelectedAsync(string cellCode)
        {
            var cell = await _cellRepository.FindByCodeAsync(cellCode);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Selected.ToString());
            await _cellRepository.UpdateAsync(cell);
            Log.Warning($"库位:{cellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
        }
        public async Task SetAsEnableAsync(string cellCode)
        {
            var cell = await _cellRepository.FindByCodeAsync(cellCode);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            await _cellRepository.UpdateAsync(cell);
            //Log.Warning($"库位:{cellCode}的状态设置为Enable。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
        }

        /// <summary>
        /// 按库位编码更新运行状态，仅允许 Enable、Disable。
        /// </summary>
        public async Task<Cell> UpdateRunStatusByCodeAsync(string cellCode, string runStatus)
        {
            if (!Enum.TryParse<CellRunStatus>(runStatus, ignoreCase: true, out var status)
                || (status != CellRunStatus.Enable && status != CellRunStatus.Disable))
            {
                throw new UserFriendlyException(message: "运行状态仅支持 Enable 或 Disable");
            }
            var cell = await _cellRepository.FindByCodeAsync(cellCode);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(status.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }

        public async Task SetSelectedAsync(int cellId)
        {
            var cell = await _cellRepository.FindByIdAsync(cellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Selected.ToString());
            await _cellRepository.UpdateAsync(cell);
            //Log.Warning($"库位:{cell.CellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
        }
        public async Task SetAsEnableAsync(int cellId)
        {
            var cell = await _cellRepository.FindByIdAsync(cellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            await _cellRepository.UpdateAsync(cell);
            Log.Warning($"库位:{cell.CellCode}的状态设置为Enable。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
        }

        /// <summary>
        /// 入库库位设置
        /// </summary>
        /// <param name="cellName"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<Cell> SetAsStockInAsync(string cellName)
        {
            var cell = await _cellRepository.FindByCodeAsync(cellName);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            cell.SetCellStatus(CellStatus.Have.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }
        public async Task<Cell> SetAsStockInAsync(int cellId)
        {
            var cell = await _cellRepository.FindByIdAsync(cellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            cell.SetCellStatus(CellStatus.Have.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }
        /// <summary>
        /// 出库库位设置
        /// </summary>
        /// <param name="cellName"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        ///
        public async Task<Cell> SetAsStockOutAsync(string cellName)
        {
            var cell = await _cellRepository.FindByCodeAsync(cellName);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            cell.SetCellStatus(CellStatus.Nohave.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }
        public async Task<Cell> SetAsStockOutAsync(int cellId)
        {
            var cell = await _cellRepository.FindByIdAsync(cellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            cell.SetCellStatus(CellStatus.Nohave.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }

        /// <summary>
        /// 分配一个空闲库位（Cell 类型）。
        /// </summary>
        /// <param name="excludeCellYLayer4">为 true 时不分配 Cell_y=4（第四层，库位编码 z-x-y 末位）。</param>
        /// <param name="preferDescendingCellY">为 true 时同 z、x 下优先更大 Cell_y（如 9-4-4 优先于 9-4-3）。</param>
        public async Task<Cell> GetIdelCellAsync(bool excludeCellYLayer4 = false, bool preferDescendingCellY = false)
        {
            var idelCells = await _cellRepository.GetListAsync(f => f.CellType == CellType.Cell
                & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable);
            IEnumerable<Cell> candidates = idelCells;
            if (excludeCellYLayer4)
            {
                candidates = candidates.Where(c => c.Cell_y != 4);
            }

            var list = candidates.ToList();
            if (list.Count == 0)
            {
                return null;
            }

            if (preferDescendingCellY)
            {
                return list
                    .OrderByDescending(s => s.Cell_z)
                    .ThenBy(s => s.Cell_x)
                    .ThenByDescending(s => s.Cell_y)
                    .FirstOrDefault();
            }

            return list
                .OrderByDescending(s => s.Cell_z)
                .ThenBy(s => s.Cell_y)
                .ThenBy(s => s.Cell_x)
                .FirstOrDefault();
        }

        /// <summary>
        /// 分配一个空闲库位：CTU 货位，排除 92 排（输送线缓存）、93 排（地面热翻斗备料位，如 93-x-1）。
        /// 默认排序：z、y、x 均从小到大（输送线 createSSXBoxIn 等）。
        /// </summary>
        /// <param name="excludeCellYLayer4">createSSXBoxIn：首条物料名称含「内圈」时不分配 Cell_y=4。</param>
        /// <param name="preferDescendingCellY">createSSXBoxIn：首条物料名称含「外圈」时同 z、x 下 Cell_y 从大到小。</param>
        /// <returns></returns>
        public async Task<Cell> GetIdelCellAsync2(bool excludeCellYLayer4 = false, bool preferDescendingCellY = false)
        {
            var idelCells = await _cellRepository.GetListAsync(f => f.CellType == CellType.CTUCell
                & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
                & f.Cell_z != 92 & f.Cell_z != 93);
            IEnumerable<Cell> candidates = idelCells;
            if (excludeCellYLayer4)
            {
                candidates = candidates.Where(c => c.Cell_y != 4);
            }

            var list = candidates.ToList();
            if (list.Count == 0)
            {
                return null;
            }

            if (preferDescendingCellY)
            {
                return list
                    .OrderBy(s => s.Cell_z)
                    .ThenBy(s => s.Cell_x)
                    .ThenByDescending(s => s.Cell_y)
                    .FirstOrDefault();
            }

            return list
                .OrderBy(s => s.Cell_z)
                .ThenBy(s => s.Cell_y)
                .ThenBy(s => s.Cell_x)
                .FirstOrDefault();
        }
        /// <summary>
        /// 根据区域码获取库位清单
        /// </summary>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<List<int>> GetCellidsByAreaCode(string areaCode)
        {
            //areaCode 编码规则 与库位编码一致  不补位  z-x-y
            List<int> iLists = null;
            if (areaCode == "0-0-0")
            {
                //iLists = _cellRepository.GetAll().Where(x => x.CellType == "Cell").Select(x => x.Id).ToList();
                List<Cell> cellsAll = await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell);
                iLists = new List<int>();
                for (int ii = 0; ii < cellsAll.Max(x => x.Cell_z); ii++)
                {
                    for (int i = 1; i < cellsAll.Max(x => x.Cell_y) + 1; i++)
                    {
                        if (Convert.ToBoolean(i % 2))
                        {
                            iLists.AddRange(cellsAll.Where(x => x.Cell_y == i & x.Cell_z == ii).OrderBy(y => y.Cell_x).Select(x => x.Id).ToList());
                        }
                        else
                        {
                            iLists.AddRange(cellsAll.Where(x => x.Cell_y == i & x.Cell_z == ii).OrderByDescending(y => y.Cell_x).Select(x => x.Id).ToList());
                        }
                    }
                }
                return iLists;
            }
            try
            {
                string[] areaCodes = areaCode.Split('-');
                if (areaCodes[0] != "0")
                {
                    if (areaCodes[2] != "0")
                    {
                        if (areaCodes[1] == "0")
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_y == Convert.ToInt32(areaCodes[2]))).OrderBy(y => y.Cell_x).Select(x => x.Id).ToList();
                        }
                        else
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_x == Convert.ToInt32(areaCodes[1]) & x.Cell_y == Convert.ToInt32(areaCodes[2]))).Select(x => x.Id).ToList();
                        }
                    }
                    else
                    {
                        if (areaCodes[1] != "0")
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_x == Convert.ToInt32(areaCodes[1]))).OrderBy(y => y.Cell_y).Select(x => x.Id).ToList();
                        }
                        else
                        {
                            List<Cell> cells = await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]));
                            iLists = new List<int>();
                            for (int i = 1; i < cells.Max(x => x.Cell_y) + 1; i++)
                            {
                                if (Convert.ToBoolean(i % 2))
                                {
                                    iLists.AddRange(cells.Where(x => x.Cell_y == i).OrderBy(y => y.Cell_x).Select(x => x.Id).ToList());
                                }
                                else
                                {
                                    iLists.AddRange(cells.Where(x => x.Cell_y == i).OrderByDescending(y => y.Cell_x).Select(x => x.Id).ToList());
                                }
                            }
                            //iLists = _cellRepository.GetAll().Where(x => x.CellType == "Cell" & x.Cell_z == Convert.ToInt32(areaCodes[0])).Select(x => x.Id).ToList();
                            //增加排序进行S扫描
                        }
                    }

                }
                return iLists;
            }
            catch (Exception)
            {

                throw new UserFriendlyException("操作失败", "区域编码错误");
            }

        }

        /// <summary>
        /// 根据区域码获取库位清单
        /// </summary>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<List<Cell>> GetCellsByAreaCode(string areaCode)
        {
            //areaCode 编码规则 与库位编码一致  不补位  z-x-y
            List<Cell> iLists = null;
            if (areaCode == "0-0-0")
            {
                //iLists = _cellRepository.GetAll().Where(x => x.CellType == "Cell").Select(x => x.Id).ToList();
                List<Cell> cellsAll = await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell);
                iLists = new List<Cell>();
                for (int ii = 0; ii < cellsAll.Max(x => x.Cell_z); ii++)
                {
                    for (int i = 1; i < cellsAll.Max(x => x.Cell_y) + 1; i++)
                    {

                        iLists.AddRange(cellsAll.Where(x => x.Cell_y == i & x.Cell_z == ii).OrderBy(y => y.Cell_x));

                    }
                }
                return iLists;
            }
            try
            {
                string[] areaCodes = areaCode.Split('-');
                if (areaCodes[0] != "0")
                {
                    if (areaCodes[2] != "0")
                    {
                        if (areaCodes[1] == "0")
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_y == Convert.ToInt32(areaCodes[2]))).OrderBy(y => y.Cell_x).ToList();
                        }
                        else
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_x == Convert.ToInt32(areaCodes[1]) & x.Cell_y == Convert.ToInt32(areaCodes[2]))).ToList();
                        }
                    }
                    else
                    {
                        if (areaCodes[1] != "0")
                        {
                            iLists = (await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]) & x.Cell_x == Convert.ToInt32(areaCodes[1]))).OrderBy(y => y.Cell_y).ToList();
                        }
                        else
                        {
                            List<Cell> cells = await _cellRepository.GetListAsync(x => x.CellType == CellType.Cell & x.Cell_z == Convert.ToInt32(areaCodes[0]));
                            iLists = new List<Cell>();
                            for (int i = 1; i < cells.Max(x => x.Cell_y) + 1; i++)
                            {
                                iLists.AddRange(cells.Where(x => x.Cell_y == i).OrderBy(y => y.Cell_x).ToList());
                            }
                            //iLists = _cellRepository.GetAll().Where(x => x.CellType == "Cell" & x.Cell_z == Convert.ToInt32(areaCodes[0])).Select(x => x.Id).ToList();
                            //增加排序进行S扫描
                        }
                    }

                }
                return iLists;
            }
            catch (Exception)
            {

                throw new UserFriendlyException("操作失败", "区域编码错误");
            }

        }

        public async Task<Cell> GetByNameAsync(string cellName, bool checkEnable = false)
        {

            var cellEntity = await _cellRepository.FindByNameAsync(cellName);
            if (checkEnable)
            {
                if (cellEntity == null)
                {
                    return null;
                }
                if (cellEntity.RunStatus != CellRunStatus.Enable || cellEntity.CellStatus != CellStatus.Nohave)
                {
                    return null;
                }
            }
            return cellEntity;
        }

        /// <summary>
        /// 为CTU分配库位
        /// </summary>
        /// <param name="goodsCode"></param>
        /// <param name="instrumentType"></param>
        /// <param name="testDate"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<Shelf> AllocationDestCellForCTUAsync(string goodsCode, InstrumentType instrumentType, DateTime testDate)
        {
            //step1查询所有有货架的库位
            var entityList = await _cellRepository.GetCTUEnableCellsAsync();
            string cellCodes = "";
            entityList.ForEach(a => cellCodes += "'" + a.CellCode + "',");
            cellCodes = cellCodes.TrimEnd(',');
            //step2 获取满足分配要求的库位
            return await _shelfManager.AllocationDestCellForCTUAsync(cellCodes, instrumentType, testDate);
        }
        /// <summary>
        /// 自动分配CTU入库库位（与 GetIdelCellAsync2 相同过滤：不分配 92/93 排）。
        /// 默认 z、y、x 从小到大（createCTUIn 等）；组盘入库 fallback 可传 <paramref name="preferHigherCellZ"/> 为 true 使 z 从大到小。
        /// </summary>
        /// <param name="warehouseId">仓库</param>
        /// <param name="preferHigherCellZ">true：z 越大越优先；false：z 从小到大</param>
        /// <param name="excludeCellYLayer4">为 true 时不分配 Cell_y=4（第四层）。</param>
        /// <param name="preferDescendingCellY">为 true 时同 z、x 下 Cell_y 从大到小（如 9-4-4 先于 9-4-3）。</param>
        public async Task<Cell> AllocationCellForCTUInAsync(int warehouseId, bool preferHigherCellZ = false,
            bool excludeCellYLayer4 = false, bool preferDescendingCellY = false)
        {
            var cellList = (await _cellRepository
                    .GetListAsync(f => f.WarehouseId == warehouseId & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
                                       & f.CellType == CellType.CTUCell & f.Cell_z != 92 & f.Cell_z != 93))
                .ToList();
            if (excludeCellYLayer4)
            {
                cellList = cellList.Where(c => c.Cell_y != 4).ToList();
            }

            if (preferDescendingCellY)
            {
                return preferHigherCellZ
                    ? cellList.OrderByDescending(s => s.Cell_z).ThenBy(s => s.Cell_x).ThenByDescending(s => s.Cell_y)
                        .FirstOrDefault()
                    : cellList.OrderBy(s => s.Cell_z).ThenBy(s => s.Cell_x).ThenByDescending(s => s.Cell_y)
                        .FirstOrDefault();
            }

            return preferHigherCellZ
                ? cellList.OrderByDescending(s => s.Cell_z).ThenBy(s => s.Cell_y).ThenBy(s => s.Cell_x)
                    .FirstOrDefault()
                : cellList.OrderBy(s => s.Cell_z).ThenBy(s => s.Cell_y).ThenBy(s => s.Cell_x).FirstOrDefault();
        }
        /// <summary>
        /// 自动分配分拨墙库位
        /// </summary>
        /// <returns></returns>
        public async Task<Cell> AllocationCellForCTUOutAsync(int warehouseId)
        {
            //获取可用的空库位  符合料箱类型
            var cellList = await _cellRepository
                .GetListAsync(f => f.WarehouseId == warehouseId & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
               & f.CellType == CellType.WallCell & f.CellInout == "Out")
                ;
            // 低层优先  通道优先
            return cellList.OrderBy(s => s.Cell_y).ThenBy(s => s.Cell_x).FirstOrDefault();
        }

        /// <summary>
        /// 自动分配出库库位
        /// </summary>
        /// <returns></returns>
        public async Task<Cell> AllocationCellCTUOutAsync()
        {
            //获取可用的空库位  符合料箱类型
            var cellList = await _cellRepository
                .GetListAsync(f => f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
               & f.CellType == CellType.WallCell & f.CellInout == "Out")
                ;
            // 低层优先  通道优先
            return cellList.OrderBy(s => s.Cell_y).ThenBy(s => s.Cell_x).FirstOrDefault();
        }
        /// <summary>
        /// 自动分配空箱出库分拨墙库位
        /// </summary>
        /// <returns></returns>
        public async Task<Cell> AllocationCellForEmptyCTUOutAsync(int warehouseId)
        {
            //获取可用的空库位  符合料箱类型
            var cellList = await _cellRepository
                .GetListAsync(f => f.WarehouseId == warehouseId & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
               & f.CellType == CellType.WallCell & f.CellInout == "InOut")
                ;
            // 低层优先  通道优先
            return cellList.OrderBy(s => s.Cell_y).ThenBy(s => s.Cell_x).FirstOrDefault();
        }
        /// <summary>
        /// 获取出库库位
        /// </summary>
        /// <param name="warehouseId"></param>
        /// <returns></returns>
        public async Task<List<Cell>> GetOutStationsAsync(int warehouseId)
        {
            //获取可用的空库位  符合料箱类型
            var cellList = await _cellRepository
                .GetListAsync(f => f.WarehouseId == warehouseId & f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
               & f.CellType == CellType.WallCell
               //& f.CellInout == "Out"
               )
                ;
            // 低层优先  通道优先
            return cellList.OrderBy(s => s.Cell_y).ThenBy(s => s.Cell_x).ToList();
        }
        public async Task<bool> IsExistCode(string cellCode)
        {
            var cell = await _cellRepository.FindByCodeAsync(cellCode);
            if (cell != null)
                return true;
            return false;
        }

        public async Task<Cell> SetAsEnableByCellNameAsync(string cellName)
        {
            var cell = await _cellRepository.FindByNameAsync(cellName);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            cell.SetRunStatus(CellRunStatus.Enable.ToString());
            return await _cellRepository.UpdateAsync(cell);
        }
    }
}
