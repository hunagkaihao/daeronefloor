import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  CellsServiceProxy,
  PagingCellListInput,
  CellDtoPagedResultDto,
  IdIntInput,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

export const cellTypeSelectItem: SelectItem[] = [
  {
    label: '库位',
    value: 'Cell',
    key: 0,
  },
  {
    label: '站台',
    value: 'Station',
    key: 1,
  },
];

export const cellStatusSelectItem: SelectItem[] = [
  {
    label: '满货',
    value: 'Full',
    key: 0,
  },
  {
    label: '有货',
    value: 'Having',
    key: 1,
  },
  {
    label: '无货',
    value: 'Nohave',
    key: 2,
  },
  {
    label: '空容器',
    value: 'Pallet',
    key: 3,
  },
];

export const runStatusSelectItem: SelectItem[] = [
  {
    label: '禁用',
    value: 'Disable',
    key: 0,
  },
  {
    label: '可用',
    value: 'Enable',
    key: 1,
  },
  {
    label: '运行',
    value: 'Run',
    key: 2,
  },
  {
    label: '选定',
    value: 'Selected',
    key: 3,
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.warehouse.cellManagement_stationCode'),
    dataIndex: 'cellCode',
  },
  {
    title: t('routes.warehouse.cellManagement_stationName'),
    dataIndex: 'cellName',
  },
  {
    title: t('routes.warehouse.cellManagement_cellType'),
    dataIndex: 'cellType',
    customRender: ({ text }) => {
      return cellTypeSelectItem.filter((f) => f.value == text)[0].label;
    },
  },
  {
    title: t('站台状态'),
    dataIndex: 'cellStatus',
    customRender: ({ text }) => {
      return cellStatusSelectItem.filter((f) => f.value == text)[0].label;
    },
  },
  {
    title: t('运行状态'),
    dataIndex: 'runStatus',
    customRender: ({ text }) => {
      return runStatusSelectItem.filter((f) => f.value == text)[0].label;
    },
  },
  {
    title: t('routes.warehouse.cellManagement_createTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.warehouse.cellManagement_stationCode'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'cellCode',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_stationCode'),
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
    field: 'cellType',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_cellType'),
    labelWidth: 85,
    required: true,
    defaultValue: 'Station',
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
      disabled: true,
    },
  },
  {
    field: 'cellName',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_stationName'),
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
    field: 'cellCode',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_stationCode'),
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
    field: 'cellType',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_cellType'),
    labelWidth: 85,
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
      disabled: true,
    },
  },
  {
    field: 'cellName',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_stationName'),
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

export const cellChartFormSchema: FormSchema[] = [
  {
    field: 'rowcn',
    component: 'Select',
    label: t('选择货架') + ':',
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    componentProps: {
      options: [],
    },
  },
  {
    field: 'cellCode',
    component: 'Input',
    label: t('库位') + ':',
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    componentProps: {
      autocomplete: 'off',
      disabled: true,
    },
  },
];

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingCellListInput
): Promise<CellDtoPagedResultDto> {
  const _cellsServiceProxy = new CellsServiceProxy();
  return _cellsServiceProxy.stationpage(params);
}

/**
 * 创建书籍
 * @param param0
 */
export async function createCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _cellsServiceProxy = new CellsServiceProxy();
  await _cellsServiceProxy.createStation(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteCellAsync({ id, reload }) {
  try {
    const _cellsServiceProxy = new CellsServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _cellsServiceProxy.delete(request);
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
export async function updateCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _cellsServiceProxy = new CellsServiceProxy();
  await _cellsServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
