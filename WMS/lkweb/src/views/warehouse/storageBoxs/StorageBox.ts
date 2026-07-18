import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  StorageBoxsServiceProxy,
  StockTasksServiceProxy,
  CreateStockTaskDto,
  PagingStorageBoxListInput,
  StorageBoxDtoPagedResultDto,
  PagingStorageBoxDetailInput,
  IStorageBoxDetailDtoPagedResultDto,
  DeleteStorageBoxDetailInput,
  IdIntInput,
  AgvTasksServiceProxy,
  RebindStorageBoxCellDto,
  UnbindStorageBoxCellDto,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

export const tableColumns: BasicColumn[] = [
  {
    title: t('容器编号'),
    dataIndex: 'storageBoxBarcode',
    width: 140,
    ellipsis: true,
  },
  {
    title: t('库位'),
    dataIndex: 'cellCode',
    width: 120,
    ellipsis: true,
  },
  // {
  //   title: t('routes.warehouse.storageBoxManagement_createTime'),
  //   dataIndex: 'creationTime',
  //   customRender: ({ text }) => {
  //     return moment(text).format('YYYY-MM-DD HH:mm:ss');
  //   },
  // },
];

const wrapCellStyle = (): Record<string, string> => ({
  whiteSpace: 'normal',
  wordBreak: 'break-word',
  verticalAlign: 'top',
  lineHeight: '1.4',
});

const wrapCellStyleCentered = (): Record<string, string> => ({
  ...wrapCellStyle(),
  textAlign: 'center',
  verticalAlign: 'middle',
});

export const tableDetailColumns: BasicColumn[] = [
  {
    title: t('容器编号'),
    dataIndex: 'storageBoxBarcode',
    width: 68,
    ellipsis: true,
  },
  {
    title: t('routes.material.goodsManagement_goodsProperty1'),
    dataIndex: 'goodsProperty1',
    width: 72,
    ellipsis: true,
  },
  {
    title: t('routes.material.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
    width: 84,
    align: 'center',
    ellipsis: false,
    customCell: () => ({ style: wrapCellStyleCentered() }),
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
    width: 100,
    ellipsis: false,
    customCell: () => ({ style: wrapCellStyle() }),
  },
  // {
  //   title: t('routes.warehouse.storageBoxDetailManagement_goodsBatchNo'),
  //   dataIndex: 'goodsBatchNo',
  //   width: 100,
  // },
  {
    title: t('routes.warehouse.storageBoxDetailManagement_quantity'),
    dataIndex: 'quantity',
    width: 44,
    align: 'center',
  },
  // {
  //   title: t('routes.material.goodsManagement_goodsUnits'),
  //   dataIndex: 'goodsUnits',
  //   width: 50,
  // },
  // {
  //   title: t('routes.warehouse.storageBoxManagement_createTime'),
  //   dataIndex: 'creationTime',
  //   customRender: ({ text }) => {
  //     return moment(text).format('YYYY-MM-DD HH:mm:ss');
  //   },
  // },
];

/** 查询区输入框：铺满栅格，避免固定 maxWidth 导致“短输入框+大片留白” */
const searchInputProps = (placeholder: string) => ({
  placeholder,
  autocomplete: 'off',
  allowClear: true,
  style: { width: '100%' },
});

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('容器编号'),
    component: 'Input',
    /* 仅使用 span，不按 xs 断行，保证与按钮始终同一行（配合表 single  row wrap:false） */
    colProps: { span: 8 },
    componentProps: searchInputProps(t('容器')),
  },
  {
    field: 'cellCode',
    label: t('所在库位'),
    component: 'Input',
    colProps: { span: 8 },
    componentProps: searchInputProps(t('库位')),
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'storageBoxBarcode',
    component: 'Input',
    label: t('容器编号'),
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
    field: 'storageBoxBarcode',
    component: 'Input',
    label: t('容器编号'),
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

export const bindCellFormSchema: FormSchema[] = [
  {
    field: 'storageBoxBarcode',
    component: 'Input',
    label: t('容器编号'),
    labelWidth: 100,
    componentProps: { disabled: true },
    colProps: { span: 24 },
  },
  {
    field: 'newCellName',
    component: 'Input',
    label: t('库位'),
    labelWidth: 100,
    required: true,
    colProps: { span: 24 },
    componentProps: { autocomplete: 'off' },
  },
  {
    field: 'ctnrTyp',
    component: 'Input',
    label: t('容器类型'),
    labelWidth: 100,
    defaultValue: '1',
    colProps: { span: 24 },
    componentProps: { autocomplete: 'off' },
  },
];

export const unbindCellFormSchema: FormSchema[] = [
  {
    field: 'cellCode',
    component: 'Input',
    label: t('当前库位'),
    labelWidth: 100,
    componentProps: { disabled: true },
    colProps: { span: 24 },
  },
  {
    field: 'ctnrTyp',
    component: 'Input',
    label: t('容器类型'),
    labelWidth: 100,
    defaultValue: '1',
    colProps: { span: 24 },
    componentProps: { autocomplete: 'off' },
  },
];

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingStorageBoxListInput
): Promise<StorageBoxDtoPagedResultDto> {
  if (params.filter == undefined) {
    params.filter = '';
  }
  if (params.cellCode == undefined) {
    params.cellCode = '';
  }
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return _storageBoxsServiceProxy.page(params);
}

/**
 * 分页明细列表
 * @param params
 * @returns
 */
export async function getDetaiTableListAsync(
  params: PagingStorageBoxDetailInput
): Promise<IStorageBoxDetailDtoPagedResultDto> {
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return _storageBoxsServiceProxy.pageDetail(params);
}

/**
 * 创建书籍
 * @param param0
 */
export async function createStorageBoxAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  await _storageBoxsServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}
/**
 * 批量创建
 * @param param0
 */
export async function createManyStorageBoxAsync({ request, changeOkLoading, closeModal }) {
  changeOkLoading(true);
  // await validate();
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  await _storageBoxsServiceProxy.createMany(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  // resetFields();
  closeModal();
}
/**
 * 删除用户
 * @param param0
 */
export async function deleteStorageBoxAsync({ id, reload }) {
  try {
    const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _storageBoxsServiceProxy.delete(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function deleteStorageBoxDetailAsync({ id, storageBoxId, reloadDetail }) {
  try {
    const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
    openFullLoading();
    const request = new DeleteStorageBoxDetailInput();
    request.id = id;
    request.storageBoxId = storageBoxId;
    await _storageBoxsServiceProxy.deleteDetail(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reloadDetail();
  } catch (error) {
    closeFullLoading();
  }
}

export async function agvTaskAssignAsync({ storageBoxBarcode, reload }) {
  try {
    const _agvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    // const request = new CreateStockTaskDto();
    // request.storageBoxBarcode = storageBoxBarcode;
    await _agvTasksServiceProxy.createCTUStockIn(storageBoxBarcode);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function taskAssignAsync({ storageBoxId, manageTypeCode, startCellCode, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new CreateStockTaskDto();
    request.storageBoxId = storageBoxId;
    request.manageTypeCode = manageTypeCode;
    request.startCellCode = startCellCode;
    await _stockTasksServiceProxy.createIn(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function taskAssignOutAsync({ storageBoxId, manageTypeCode, endCellCode, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new CreateStockTaskDto();
    request.storageBoxId = storageBoxId;
    request.manageTypeCode = manageTypeCode;
    request.endCellCode = endCellCode;
    await _stockTasksServiceProxy.createOut(request);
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
export async function updateStorageBoxAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  await _storageBoxsServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function bindStorageBoxCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}): Promise<boolean> {
  try {
    changeOkLoading(true);
    await validate();
    const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
    const body = new RebindStorageBoxCellDto();
    body.storageBoxBarcode = request.storageBoxBarcode;
    body.newCellName = request.newCellName;
    body.ctnrTyp = request.ctnrTyp ?? '1';
    const result = await _storageBoxsServiceProxy.bindCell(body);
    if (result.success) {
      message.success(result.message || t('common.operationSuccess'));
      resetFields();
      closeModal();
      return true;
    }
    message.warning(result.message || t('sys.api.operationFailed'));
    return false;
  } finally {
    changeOkLoading(false);
  }
}

export async function unbindStorageBoxCellAsync({
  storageBoxBarcode,
  ctnrTyp,
  changeOkLoading,
  closeModal,
  resetFields,
}): Promise<boolean> {
  try {
    changeOkLoading(true);
    const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
    const body = new UnbindStorageBoxCellDto();
    body.storageBoxBarcode = storageBoxBarcode;
    body.ctnrTyp = ctnrTyp ?? '1';
    const result = await _storageBoxsServiceProxy.unbindCell(body);
    if (result.success) {
      message.success(result.message || t('common.operationSuccess'));
      resetFields();
      closeModal();
      return true;
    }
    message.warning(result.message || t('sys.api.operationFailed'));
    return false;
  } finally {
    changeOkLoading(false);
  }
}
