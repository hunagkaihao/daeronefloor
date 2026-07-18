import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  StockTasksServiceProxy,
  CellsServiceProxy,
  PagingPlanListInput,
  StockTaskDtoPagedResultDto,
  PagingStockTaskDetailInput,
  StockTaskDetailDtoPagedResultDto,
  CellDtoListResultDto,
  IdIntInput,
  ManageType,
  ManageStatus,
  PlansServiceProxy,
  PlanDtoPagedResultDto,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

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
    label: '空容器出库',
    value: ManageType[ManageType.EmptyStockOut],
    key: ManageType.EmptyStockOut,
  },
  {
    label: '空容器入库',
    value: ManageType[ManageType.EmptyStockIn],
    key: ManageType.EmptyStockIn,
  },
  {
    label: '盘点下架',
    value: ManageType[ManageType.HpAnnualCheckDown],
    key: ManageType.HpAnnualCheckDown,
  },
];

export const manageStatusSelectItem: SelectItem[] = [
  {
    label: 'All',
    value: 'All',
    key: 99,
  },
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
  {
    label: '执行中',
    value: ManageStatus[ManageStatus.Executing],
    key: ManageStatus.Executing,
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('单据编号'),
    dataIndex: 'planCode',
  },
  {
    title: t('单据类型'),
    dataIndex: 'planTypeCode',
    
  },
//   {
//     title: t('routes.stockTask.stockTaskManagement_manageStatus'),
//     dataIndex: 'manageStatus',
    
//   },
//   {
//     title: t('routes.stockTask.stockTaskManagement_startCellCode'),
//     dataIndex: 'startCellCode',
//   },
  {
    title: t('ID'),
    dataIndex: 'id',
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
    title: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    dataIndex: 'stockTaskBarcode',
  },
  {
    title: t('routes.warehouse.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
  },
  {
    title: t('routes.material.goodsManagement_goodsSpec'),
    dataIndex: 'goodsSpec',
  },
  {
    title: t('routes.material.goodsManagement_goodsBand'),
    dataIndex: 'goodsBand',
  },
  {
    title: t('routes.material.goodsManagement_goodsBatchNo'),
    dataIndex: 'goodsBatchNo',
  },
  {
    title: t('routes.stockTask.stockTaskManagement_quantity'),
    dataIndex: 'quantity',
  },
  {
    title: t('routes.material.goodsManagement_goodsUnits'),
    dataIndex: 'goodsUnits',
    width: 50,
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
    label: t('单据编号'),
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
//   {
//     field: 'manageStatus',
//     component: 'Select',
//     label: t('任务状态'),
//     labelWidth: 130,
//     defaultValue: 'All', //设置默认值
//     required: true,
//     colProps: {
//       span: 6,
//     },
//     componentProps: {
//       //设置选项值
//       options: manageStatusSelectItem,
      
//     },
//   },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'stockTaskBarcode',
    component: 'Input',
    label: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
];

export const editFormSchema: FormSchema[] = [
  {
    field: 'planCode',
    component: 'Input',
    label: t('单据编号'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
  {
    field: 'planTypeCode',
    component: 'Input',
    label: t('单据类型'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
  {
    field: 'id',
    component: 'Input',
    label: t('ID'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
];

export const editSCellFormSchema: FormSchema[] = [
  {
    field: 'stockBarcode',
    component: 'Input',
    label: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
  {
    field: 'startCellId',
    component: 'Select',
    label: t('routes.admin.bookManagement_type'),
    labelWidth: 130,
    // defaultValue: 'Undefined', //设置默认值
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      showSearch: true,
      optionFilterProp: 'label', //通过label进行查询
      //设置选项值
      // options:
      //disabled: true,
    },
  },
];

export const editECellFormSchema: FormSchema[] = [
  {
    field: 'stockBarcode',
    component: 'Input',
    label: t('routes.stockTask.stockTaskManagement_stockTaskBarcode'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
    },
  },
  {
    field: 'EndCellId',
    component: 'Select',
    label: t('routes.admin.bookManagement_type'),
    labelWidth: 130,
    // defaultValue: 'Undefined', //设置默认值
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      showSearch: true,
      optionFilterProp: 'label', //通过label进行查询
      //设置选项值
      // options:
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
  params: PagingPlanListInput
): Promise<PlanDtoPagedResultDto> {
  const _stockTasksServiceProxy = new PlansServiceProxy();
  return _stockTasksServiceProxy.page(params);
}

/**
 * 分页明细列表
 * @param params
 * @returns
 */
export async function getDetaiTableListAsync(
  params: PagingStockTaskDetailInput
): Promise<StockTaskDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return _stockTasksServiceProxy.pageDetail(params);
}

export async function getAllCellAsync(): Promise<CellDtoListResultDto> {
  const _cellServiceProxy = new CellsServiceProxy();
  return _cellServiceProxy.all();
}

/**
 * 创建书籍
 * @param param0
 */
export async function createStockTaskAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _stockTasksServiceProxy = new PlansServiceProxy();
  await _stockTasksServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteStockTaskAsync({ id, reload }) {
  try {
    const _stockTasksServiceProxy = new PlansServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _stockTasksServiceProxy.delete(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function taskCompletedAsync({ id, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _stockTasksServiceProxy.taskCompleted(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
export async function executeTaskAsync({ id, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _stockTasksServiceProxy.taskExecute(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
export async function cancelTaskAsync({ id, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _stockTasksServiceProxy.taskCancel(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

/**
 * 编辑用户
 * @param param0
 */
export async function updateStockTaskAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _stockTasksServiceProxy = new PlansServiceProxy();
  await _stockTasksServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function SetStartCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  await _stockTasksServiceProxy.updateSCell(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function SetEndCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  await _stockTasksServiceProxy.updateECell(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}



