using AutoMapper;
using WarehouseManagement.AgvTasks.Aggregates;
using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.Cells;
using WarehouseManagement.Cells.Dto;
using WarehouseManagement.Checks.Aggregates;
using WarehouseManagement.Checks.Dto;
using WarehouseManagement.ContainerTypes.Dto;
using WarehouseManagement.Goodss.Aggregates;
using WarehouseManagement.Goodss.Dto;
using WarehouseManagement.LogFiles;
using WarehouseManagement.LogFiles.Dto;
using WarehouseManagement.Plans.Aggregates;
using WarehouseManagement.Plans.Dto;
using WarehouseManagement.ReceiveRestApis;
using WarehouseManagement.ReceiveRestApis.Dto;
using WarehouseManagement.SendRestApis;
using WarehouseManagement.SendRestApis.Dto;
using WarehouseManagement.Shelfs.Aggregates;
using WarehouseManagement.Shelfs.Dto;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.TaskHiss.Aggregates;
using WarehouseManagement.TaskHiss.Dto;
using WarehouseManagement.TestSites;
using WarehouseManagement.TestSites.Dto;
using WarehouseManagement.Warehouses.Aggregates;
using WarehouseManagement.Warehouses.Dto;
using WarehouseManagement.PreCallTasks.Aggregates;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement;

public class WarehouseManagementApplicationAutoMapperProfile : Profile
{
    public WarehouseManagementApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
        CreateMap<CreateGoodsDto, Goods>(MemberList.None); ;
        CreateMap<Goods, CreateGoodsDto>();
        CreateMap<UpdateGoodsDto, Goods>(MemberList.None); ;
        CreateMap<Goods, UpdateGoodsDto>();
        CreateMap<Goods, GoodsDto>();

        CreateMap<CreateStorageBoxDto, StorageBox>(MemberList.None); ;
        CreateMap<StorageBox, CreateStorageBoxDto>();
        CreateMap<UpdateStorageBoxDto, StorageBox>(MemberList.None); ;
        CreateMap<StorageBox, UpdateStorageBoxDto>();
        CreateMap<StorageBox, StorageBoxDto>(MemberList.None);
        CreateMap<StorageBoxDetail, PagingStorageBoxDetailOutput>();
        CreateMap<StorageBoxGoods, PagingStorageBoxGoodsOutput>();
        CreateMap<StorageBoxDetail, StorageBoxDetailDto>(MemberList.None);

        CreateMap<CreateCellDto, Cell>(MemberList.None); 
        CreateMap<Cell, CreateCellDto>();
        CreateMap<UpdateCellDto, Cell>(MemberList.None); 
        CreateMap<Cell, UpdateCellDto>();
        CreateMap<Cell, CellDto>();


        CreateMap<CreateStockTaskDto, StockTask>(MemberList.None); ;
        CreateMap<StockTask, CreateStockTaskDto>(MemberList.None);
        CreateMap<UpdateStockTaskDto, StockTask>(MemberList.None); ;
        CreateMap<StockTask, UpdateStockTaskDto>();
        CreateMap<StockTask, StockTaskDto>(MemberList.None);
        CreateMap<StockTaskDetail, PagingStockTaskDetailOutput>();
        CreateMap<StockTaskDetail, StockTaskDetailDto>(MemberList.None);

        CreateMap<TaskHis, TaskHisDto>(MemberList.None);
        CreateMap<TaskHisDetail, TaskHisDetailDto>(MemberList.None);

        CreateMap<CreateShelfDto, Shelf>(MemberList.None); ;
        CreateMap<Shelf, CreateShelfDto>();
        CreateMap<UpdateShelfDto, Shelf>(MemberList.None); ;
        CreateMap<Shelf, UpdateShelfDto>();
        CreateMap<Shelf, ShelfDto>(MemberList.None);
        CreateMap<ShelfDetail, ShelfDetailDto>(MemberList.None);

        CreateMap<CreateAgvTaskDto, AgvTask>(MemberList.None); ;
        CreateMap<AgvTask, CreateAgvTaskDto>(MemberList.None);
        CreateMap<UpdateAgvTaskDto, AgvTask>(MemberList.None); ;
        CreateMap<AgvTask, UpdateAgvTaskDto>();
        CreateMap<AgvTask, AgvTaskDto>(MemberList.None);

        CreateMap<CreateTestSiteDto, TestSite>(MemberList.None);
        CreateMap<TestSite, CreateTestSiteDto>();
        CreateMap<UpdateTestSiteDto, TestSite>(MemberList.None);
        CreateMap<TestSite, UpdateTestSiteDto>();
        CreateMap<TestSite, TestSiteDto>();

        CreateMap<UpdatePlanDto, Plan>(MemberList.None); ;
        CreateMap<Plan, UpdatePlanDto>();
        CreateMap<Plan, PlanDto>(MemberList.None);

        //CreateMap<UpdateCheckDto, Check>(MemberList.None); ;
        //CreateMap<Check, UpdateCheckDto>();
        CreateMap<Check, CheckDto>(MemberList.None);
        CreateMap<CheckDetail, CheckDetailDto>(MemberList.None);

        CreateMap<CreateWarehouseDto, Warehouse>(MemberList.None);
        CreateMap<Warehouse, CreateWarehouseDto>();
        CreateMap<UpdateWarehouseDto, Warehouse>(MemberList.None);
        CreateMap<Warehouse, UpdateWarehouseDto>();
        CreateMap<Warehouse, WarehouseDto>();

        CreateMap<CreateWarehouseAreaDto, WarehouseArea>(MemberList.None);
        CreateMap<WarehouseArea, CreateWarehouseAreaDto>();
        CreateMap<UpdateWarehouseAreaDto, WarehouseArea>(MemberList.None);
        CreateMap<WarehouseArea, UpdateWarehouseAreaDto>();
        CreateMap<WarehouseArea, WarehouseAreaDto>();

        CreateMap<CreateContainerTypeDto, ContainerType>(MemberList.None);
        CreateMap<ContainerType, CreateContainerTypeDto>();
        CreateMap<UpdateContainerTypeDto, ContainerType>(MemberList.None);
        CreateMap<ContainerType, UpdateContainerTypeDto>();
        CreateMap<ContainerType, ContainerTypeDto>();

        CreateMap<ReceiveRestApi, ReceiveRestApiDto>();

        CreateMap<SendRestApi, SendRestApiDto>();

        CreateMap<LogFile, LogFileDto>();

        CreateMap<PreCallTask, PreCallTaskDto>(MemberList.None);
        CreateMap<CreatePreCallTaskDto, PreCallTask>(MemberList.None);
        CreateMap<UpdatePreCallTaskDto, PreCallTask>(MemberList.None);

        CreateMap<PreCallTaskGround, PreCallTaskDto>(MemberList.None);
    }
}
