import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  ShelfsServiceProxy,
  PagingShelfListInput,
  ShelfDtoPagedResultDto,
  IdIntInput,
  PagingShelfDetailInput,
  ShelfDetailDtoPagedResultDto,
  InstrumentType,
  ShelfStatus,
  DeleteShelfDetailInput,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

export const shelfStatusselectItem: SelectItem[] = [
  {
    label: '可用',
    value: ShelfStatus[ShelfStatus.Enable],
    key: ShelfStatus.Enable,
  },
  {
    label: '禁用',
    value: ShelfStatus[ShelfStatus.Disable],
    key: ShelfStatus.Disable,
  },
  {
    label: '移动',
    value: ShelfStatus[ShelfStatus.Moving],
    key: ShelfStatus.Moving,
  },
  {
    label: '锁定',
    value: ShelfStatus[ShelfStatus.Selected],
    key: ShelfStatus.Selected,
  },
];

export const instrumentTypeselectItem: SelectItem[] = [
  {
    label: '长度力学所',
    value: InstrumentType[InstrumentType.LengthMechanics],
    key: InstrumentType.LengthMechanics,
  },
  {
    label: '热工电学所',
    value: InstrumentType[InstrumentType.ThermalElectricity],
    key: InstrumentType.ThermalElectricity,
  },
  {
    label: '质量理化所',
    value: InstrumentType[InstrumentType.QualityPhysicsAndChemistry],
    key: InstrumentType.QualityPhysicsAndChemistry,
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.warehouse.shelfManagement_shelfCode'),
    dataIndex: 'shelfCode',
    width: 80,
  },
  {
    title: t('routes.warehouse.shelfManagement_maxLayerCount'),
    dataIndex: 'maxLayerCount',
    width: 120,
  },
  {
    title: t('routes.warehouse.shelfManagement_shelfStatus'),
    dataIndex: 'shelfStatus',
    customRender: ({ text }) => {
      return shelfStatusselectItem.filter((f) => f.key == text)[0].label;
    },
    width: 80,
  },
  {
    title: t('routes.warehouse.shelfManagement_position'),
    dataIndex: 'position',
    width: 100,
  },
  {
    title: t('routes.warehouse.shelfManagement_areaType'),
    dataIndex: 'areaType',
  },
  {
    title: t('routes.warehouse.goodsManagement_instrumentType'),
    dataIndex: 'instrumentType',
    customRender: ({ text }) => {
      if (text != null) {
        return instrumentTypeselectItem.filter((f) => f.key == text)[0].label;
      }
    },
  },
  {
    title: t('routes.warehouse.shelfManagement_minTestDate'),
    dataIndex: 'minTestDate',
    customRender: ({ text }) => {
      if (text != null) {
        return moment(text).format('YYYY-MM-DD');
      }
    },
  },
  {
    title: t('routes.warehouse.shelfManagement_createTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];
export const tableDetailColumns: BasicColumn[] = [
  {
    title: t('routes.warehouse.storageBoxManagement_storageBoxBarcode'),
    dataIndex: 'storageBoxBarcode',
  },
  {
    title: t('routes.warehouse.shelfManagement_layerNo'),
    dataIndex: 'layerNo',
  },
  {
    title: t('检验计划'),
    dataIndex: 'testDate',
    customRender: ({ text }) => {
      if (text != null) {
        return moment(text).format('YYYY-MM-DD');
      }
    },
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
    label: t('routes.warehouse.shelfManagement_shelfCode'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'shelfCode',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_shelfCode'),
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
    field: 'maxLayerCount',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_maxLayerCount'),
    labelWidth: 85,
    required: true,
    defaultValue: '1',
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
    field: 'shelfCode',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_shelfCode'),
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
    field: 'maxLayerCount',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_maxLayerCount'),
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
export const blindBoxFormSchema: FormSchema[] = [
  {
    field: 'storageBoxBarcode',
    component: 'Input',
    label: t('routes.warehouse.storageBoxManagement_storageBoxBarcode'),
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
    field: 'layerNo',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_layerNo'),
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

export const blindCellFormSchema: FormSchema[] = [
  {
    field: 'shelfCode',
    component: 'Input',
    label: t('routes.warehouse.shelfManagement_shelfCode'),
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
    field: 'cellCode',
    component: 'Input',
    label: t('routes.warehouse.cellManagement_cellCode'),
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
  params: PagingShelfListInput
): Promise<ShelfDtoPagedResultDto> {
  const _shelfsServiceProxy = new ShelfsServiceProxy();
  return _shelfsServiceProxy.page(params);
}
export async function getDetaiTableListAsync(
  params: PagingShelfDetailInput
): Promise<ShelfDetailDtoPagedResultDto> {
  const _shelfsServiceProxy = new ShelfsServiceProxy();
  return _shelfsServiceProxy.pagedetail(params);
}
/**
 * 创建书籍
 * @param param0
 */
export async function createShelfAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _shelfsServiceProxy = new ShelfsServiceProxy();
  await _shelfsServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteShelfAsync({ id, reload }) {
  try {
    const _shelfsServiceProxy = new ShelfsServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _shelfsServiceProxy.delete(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function deleteShelfDetailAsync({ id, shelfDetailId, reloadDetail }) {
  try {
    const _shelfsServiceProxy = new ShelfsServiceProxy();
    openFullLoading();
    const request = new DeleteShelfDetailInput();
    request.shelfId = id;
    request.shelfDetailId = shelfDetailId;
    await _shelfsServiceProxy.deleteDetail(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reloadDetail();
  } catch (error) {
    closeFullLoading();
  }
}

/**
 * 编辑用户
 * @param param0
 */
export async function updateShelfAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _shelfsServiceProxy = new ShelfsServiceProxy();
  await _shelfsServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function blindBoxAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _shelfsServiceProxy = new ShelfsServiceProxy();
  await _shelfsServiceProxy.createdetail(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function bindCellAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _shelfsServiceProxy = new ShelfsServiceProxy();
  await _shelfsServiceProxy.bindCell(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
