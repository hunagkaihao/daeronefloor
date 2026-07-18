import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  TaskHissServiceProxy,
  CellsServiceProxy,
  PagingTaskHisListInput,
  TaskHisDtoPagedResultDto,
  PagingTaskHisDetailInput,
  TaskHisDetailDtoPagedResultDto,
  CellDtoListResultDto,
  ManageType,
  ManageStatus,
} from '/@/services/ServiceProxies';
import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
import { formatManageTypeCodeLabel } from '/@/views/warehouse/formatManageTypeCodeLabel';
const { t } = useI18n();

export const manageTypeCodeSelectItem: SelectItem[] = [
  {
    label: '无计划组盘入库',
    value: ManageType[ManageType.NPFullStockIn],
    key: ManageType.NPFullStockIn,
  },
  {
    label: '无计划出库',
    value: ManageType[ManageType.NpFullStockOut],
    key: ManageType.NpFullStockOut,
  },
  {
    label: '无计划拣选出库',
    value: ManageType[ManageType.NPSortStockOut],
    key: ManageType.NPSortStockOut,
  },
  {
    label: '物料出库',
    value: ManageType[ManageType.CTUStockOut],
    key: ManageType.CTUStockOut,
  },
  {
    label: '空容器入库',
    value: ManageType[ManageType.CTUStockIn],
    key: ManageType.CTUStockIn,
  },
  {
    label: '盘点下架',
    value: ManageType[ManageType.HpAnnualCheckDown],
    key: ManageType.HpAnnualCheckDown,
  },
  {
    label: '组盘入库',
    value: ManageType[ManageType.CTUNPFullStockIn],
    key: ManageType.CTUNPFullStockIn,
  },
  {
    label: '物料出库',
    value: ManageType[ManageType.CTUNpFullStockOut],
    key: ManageType.CTUNpFullStockOut,
  },
  {
    label: '出库待转区',
    value: ManageType[ManageType.CTUNpFullStockOutDZ],
    key: ManageType.CTUNpFullStockOutDZ,
  },
  {
    label: '输送线组盘入库',
    value: ManageType[ManageType.SSXCTUNPFullStockIn],
    key: ManageType.SSXCTUNPFullStockIn,
  },
  {
    label: '输送线补充空箱',
    value: ManageType[ManageType.SSXCTUNpFullStockOut],
    key: ManageType.SSXCTUNpFullStockOut,
  },
  {
    label: '缓存线叫料任务',
    value: ManageType[ManageType.CTUTransfer],
    key: ManageType.CTUTransfer,
  },
  {
    label: '缓存线空箱入库',
    value: 'CacheLineEmptyBoxIn',
    key: 24,
  },
  {
    label: '空箱回输送线',
    value: 'HotOutEmptyToCache',
    key: 25,
  },
  {
    label: '热翻斗空满交换',
    value: ManageType[ManageType.CTUNpFullStockOutRKM],
    key: ManageType.CTUNpFullStockOutRKM,
  },
  {
    label: '备料空满交换',
    value: ManageType[ManageType.HCKMTransfer],
    key: ManageType.HCKMTransfer,
  },
  {
    label: '地面缓存位备料',
    value: ManageType[ManageType.GrdHotFlipPrepare],
    key: ManageType.GrdHotFlipPrepare,
  },
  {
    label: '地面缓存位叫料出库',
    value: ManageType[ManageType.GrdCacheAreaStockOut],
    key: ManageType.GrdCacheAreaStockOut,
  },
  {
    label: '输送线组盘入库',
    value: ManageType[ManageType.SSXCTUNPFullStockIn],
    key: ManageType.SSXCTUNPFullStockIn,
  },
];

export const manageStatusSelectItem: SelectItem[] = [
  {
    label: '等待执行',
    value: ManageStatus[ManageStatus.WaitingExecute],
    key: ManageStatus.WaitingExecute,
  },
  {
    label: '取消',
    value: ManageStatus[ManageStatus.Cancel],
    key: ManageStatus.Cancel,
  },
  {
    label: '完成',
    value: ManageStatus[ManageStatus.Complete],
    key: ManageStatus.Complete,
  },
  {
    label: '错误',
    value: ManageStatus[ManageStatus.Error],
    key: ManageStatus.Error,
  },
  {
    label: '已下达',
    value: ManageStatus[ManageStatus.OrderCatched],
    key: ManageStatus.OrderCatched,
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    dataIndex: 'stockBarcode',
  },
  {
    title: t('routes.stockTask.stockTaskManagement_manageTypeCode'),
    dataIndex: 'manageTypeCode',
    customRender: ({ text, record }) => {
      return formatManageTypeCodeLabel(text, record?.endCellPosition, manageTypeCodeSelectItem);
    },
  },
  {
    title: t('routes.stockTask.stockTaskManagement_manageStatus'),
    dataIndex: 'manageStatus',
    customRender: ({ text }) => {
      return manageStatusSelectItem.filter((f) => f.key == text)[0].label;
    },
  },
  {
    title: t('routes.stockTask.stockTaskManagement_startCellCode'),
    dataIndex: 'startCellPosition',
  },
  {
    title: t('routes.stockTask.stockTaskManagement_endCellCode'),
    dataIndex: 'endCellPosition',
  },
  {
    title: t('routes.stockTask.stockTaskManagement_creationTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const tableDetailColumns: BasicColumn[] = [
  {
    title: t('routes.warehouse.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
  },
  {
    title: t('routes.material.goodsManagement_goodsBatchNo'),
    dataIndex: 'goodsProperty1',
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
  },
  {
    title: t('质量'),
    dataIndex: 'quantity',
  },
  
  {
    title: t('routes.stockTask.stockTaskManagement_creationTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    component: 'Input',
    colProps: { span: 6 },
  },
  {
    field: 'time',
    component: 'RangePicker',
    label: '创建时间:',
    labelWidth: 80,
    colProps: { span: 6 },
    defaultValue: [moment().subtract(7, 'days'), moment().add(1, 'days')],
  },
  {
    field: 'manageTypeCode',
    component: 'Select',
    label: t('任务类型'),
    labelWidth: 130,
    defaultValue: 'All', //设置默认值
    //required: true,
    colProps: {
      span: 6,
    },
    componentProps: {
      //设置选项值
      options: [
        {
          label: '全部',
          value: 'All',
        },
        {
          label: '物料出库',
          value: 'CTUNpFullStockOut',
        },
        {
          label: '组盘入库',
          value: 'CTUNPFullStockIn',
        },
        {
          label: '空容器入库',
          value: 'CTUStockIn',
        },
        {
          label: '物料出库',
          value: 'CTUStockOut',
        },
        {
          label: '缓存线叫料任务',
          value: 'CTUTransfer',
        },
        {
          label: '缓存线空箱入库',
          value: 'CacheLineEmptyBoxIn',
        },
        {
          label: '空箱回输送线',
          value: 'HotOutEmptyToCache',
        },
        {
          label: '热翻斗空满交换',
          value: 'CTUNpFullStockOutRKM',
        },
        {
          label: '备料空满交换',
          value: 'HCKMTransfer',
        },
        {
          label: '地面缓存位备料',
          value: 'GrdHotFlipPrepare',
        },
        {
          label: '地面缓存位叫料出库',
          value: 'GrdCacheAreaStockOut',
        },
        {
          label: '输送线组盘入库',
          value: 'SSXCTUNPFullStockIn',
        },
      ],
      //disabled: true,
    },
  },
  
  {
    field: 'manageStatus',
    component: 'Select',
    label: t('任务状态'),
    labelWidth: 130,
    defaultValue: 'All', //设置默认值
    required: true,
    colProps: {
      span: 6,
    },
    componentProps: {
      //设置选项值
      options: [
        {
          label: '全部',
          value: 'All',
        },
        {
          label: '已取消',
          value: 'Cancel',
        },
        {
          label: '执行中',
          value: 'Executing',
        },
        {
          label: '已完成',
          value: 'Complete',
          // key: 2,
        },
      ],
      //disabled: true,
    },
  },
];

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingTaskHisListInput
): Promise<TaskHisDtoPagedResultDto> {
  const _taskHissServiceProxy = new TaskHissServiceProxy();
  return _taskHissServiceProxy.page(params);
}

/**
 * 分页明细列表
 * @param params
 * @returns
 */
export async function getDetaiTableListAsync(
  params: PagingTaskHisDetailInput
): Promise<TaskHisDetailDtoPagedResultDto> {
  const _taskHissServiceProxy = new TaskHissServiceProxy();
  return _taskHissServiceProxy.pageDetail(params);
}

export async function getAllCellAsync(): Promise<CellDtoListResultDto> {
  const _cellServiceProxy = new CellsServiceProxy();
  return _cellServiceProxy.all();
}
