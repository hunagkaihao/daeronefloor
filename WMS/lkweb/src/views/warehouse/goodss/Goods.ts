import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  GoodssServiceProxy,
  StorageBoxsServiceProxy,
  PagingGoodsListInput,
  GoodsDtoPagedResultDto,
  IdIntInput,
  GoodsStatus,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

export const goodsStatusselectItem: SelectItem[] = [
  {
    label: '已创建',
    value: GoodsStatus[GoodsStatus.Created],
    key: GoodsStatus.Created,
  },
  {
    label: '检前上架',
    value: GoodsStatus[GoodsStatus.PutShelfBeforeTest],
    key: GoodsStatus.PutShelfBeforeTest,
  },
  {
    label: '测试中',
    value: GoodsStatus[GoodsStatus.Testing],
    key: GoodsStatus.Testing,
  },
  {
    label: '检后上架',
    value: GoodsStatus[GoodsStatus.PutShelfAfterTest],
    key: GoodsStatus.PutShelfAfterTest,
  },
  {
    label: '检后下架',
    value: GoodsStatus[GoodsStatus.OffShelfAfterTest],
    key: GoodsStatus.OffShelfAfterTest,
  },
  {
    label: '入库上架',
    value: GoodsStatus[GoodsStatus.PutShelfStockIn],
    key: GoodsStatus.PutShelfStockIn,
  },
  {
    label: '出库完成',
    value: GoodsStatus[GoodsStatus.StockOutCompleted],
    key: GoodsStatus.StockOutCompleted,
  },
];
export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.material.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
    width: 80,
  },
  {
    title: t('品名'),
    dataIndex: 'goodsName',
    width: 80,
  },
  // {
  //   title: t('容器条码'),
  //   dataIndex: 'boxCode',
  //   width: 80,
  // },
  // {
  //   title: t('位置编码'),
  //   dataIndex: 'cellCode',
  //   width: 80,
  // },
  // {
  //   title: t('routes.material.goodsManagement_goodsStatus'),
  //   dataIndex: 'goodsStatus',
  //   customRender: ({ text }) => {
  //     return goodsStatusselectItem.filter((f) => f.key == text)[0].label;
  //   },
  //   width: 100,
  // },
  {
    title: t('routes.material.goodsManagement_createTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.material.goodsManagement_name'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'goodsCode',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsCode'),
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
    field: 'goodsName',
    component: 'Input',
    label: t('routes.material.goodsManagement_name'),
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
    field: 'goodsSpec',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsSpec'),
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
    field: 'goodsUnits',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsUnits'),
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
    field: 'customer',
    component: 'Input',
    label: t('routes.material.goodsManagement_customer'),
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
    field: 'goodsCode',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsCode'),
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
    field: 'goodsName',
    component: 'Input',
    label: t('routes.material.goodsManagement_name'),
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
    field: 'goodsSpec',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsSpec'),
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
    field: 'goodsUnits',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsUnits'),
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
    field: 'goodsCode',
    component: 'Input',
    label: t('routes.material.goodsManagement_goodsCode'),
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
    field: 'goodsName',
    component: 'Input',
    label: t('routes.material.goodsManagement_name'),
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
    field: 'storageBoxBarCode',
    component: 'Input',
    label: t('routes.material.storageBoxManagement_storageBoxBarcode'),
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
    field: 'quantity',
    component: 'Input',
    label: t('routes.material.storageBoxDetailManagement_quantity'),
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
  params: PagingGoodsListInput
): Promise<GoodsDtoPagedResultDto> {
  const _goodssServiceProxy = new GoodssServiceProxy();
  return _goodssServiceProxy.page(params);
}

/**
 * 创建书籍
 * @param param0
 */
export async function createGoodsAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _goodssServiceProxy = new GoodssServiceProxy();
  await _goodssServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteGoodsAsync({ id, reload }) {
  try {
    const _goodssServiceProxy = new GoodssServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _goodssServiceProxy.delete(request);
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
export async function updateGoodsAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _goodssServiceProxy = new GoodssServiceProxy();
  await _goodssServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

/**
 * 编辑用户
 * @param param0
 */
export async function blindBoxAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  await _storageBoxsServiceProxy.createDetailByCode(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
