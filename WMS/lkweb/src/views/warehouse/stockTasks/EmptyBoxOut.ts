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
    title: t('容器条码'),
    dataIndex: 'storageBoxBarcode',
  },
  {
    title: t('库位'),
    dataIndex: 'cellCode',
  },
  // {
  //   title: t('routes.warehouse.storageBoxManagement_createTime'),
  //   dataIndex: 'creationTime',
  //   customRender: ({ text }) => {
  //     return moment(text).format('YYYY-MM-DD HH:mm:ss');
  //   },
  // },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('容器条码'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'storageBoxBarcode',
    component: 'Input',
    label: t('容器条码'),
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

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingStorageBoxListInput
): Promise<StorageBoxDtoPagedResultDto> {
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.pageEmptyBoxs(params);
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

export async function taskAssignOutAsync({ storageBoxId, manageTypeCode, endCellCode, reload }) {
  try {
    const _stockTasksServiceProxy = new StockTasksServiceProxy();
    openFullLoading();
    const request = new CreateStockTaskDto();
    request.storageBoxId = storageBoxId;
    request.manageTypeCode = manageTypeCode;
    request.endCellCode = endCellCode;
    await _stockTasksServiceProxy.createCTUOut(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
