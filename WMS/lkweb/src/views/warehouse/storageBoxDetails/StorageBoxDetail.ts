import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  GoodssServiceProxy,
  StockTasksServiceProxy,
  PageStorageBoxDetailByOrderandGoods,
  StorageBoxDetailDtoPagedResultDto,
  StorageBoxDetailsServiceProxy,
  GoodsStatus,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
const { t } = useI18n();


export const goodsStatusselectItem: SelectItem[] = [
  {
    label: '已创建',
    value: GoodsStatus[GoodsStatus.Enable],
    key: GoodsStatus.Enable,
  },
  {
    label: '检前上架',
    value: GoodsStatus[GoodsStatus.Disable],
    key: GoodsStatus.Disable,
  },
  
];
export const tabledetailColumns: BasicColumn[] = [
  {
    title: t('routes.material.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
    width:120,
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
    ellipsis:false,
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
    width:80,
  },
  {
    title: t('批号'),
    dataIndex: 'goodsProperty1',
    width:90,
  },
  {
    title: t('数量'),
    dataIndex: 'goodsNumber',
    width:100,
  },
  {
    title: t('质量(公斤)'),
    dataIndex: 'quantity',
    width:100,
  },
  {
    title: t('库位'),
    dataIndex: 'cellCode',
    width:100,
  },
  {
    title: t('创建时间'),
    //defaultSortOrder: 'ascend',
    //sorter: (a: TableDataType, b: TableDataType) => a.creationTime - b.creationTime,
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
    width:160,
  },
];
export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.material.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
    width:120,
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
    ellipsis:false,
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
    width:80,
  },
  {
    title: t('批号'),
    dataIndex: 'goodsProperty1',
    width:90,
  },
  {
    title: t('数量'),
    dataIndex: 'goodsNumber',
    width:100,
  },
  {
    title: t('质量(公斤)'),
    dataIndex: 'quantity',
    width:100,
  },

];

type TableDataType = {
  key: string;
  name: string;
  creationTime: number;
  address: string;
};

export const searchFormSchema: FormSchema[] = [
  {
    field: 'goodsCode',
    label: t('料号'),
    component: 'Input',
    colProps: { span: 4 },
  },
  {
    field: 'goodsProperty1',
    label: t('批号'),
    component: 'Input',
    colProps: { span: 4 },
  },
  {
    field: 'goodsProperty2',
    label: t('供应商'),
    component: 'Input',
    colProps: { span: 4 },
  },
  {
    field: 'goodsName',
    label: t('品名'),
    component: 'Input',
    colProps: { span: 7 },
  },
  {
    field: 'neiQuan',
    label: t('内圈'),
    component: 'Checkbox',
    colProps: { span: 2 },
  },
  {
    field: 'waiQuan',
    label: t('外圈'),
    component: 'Checkbox',
    colProps: { span: 1 },
  },
];



export const editFormSchema: FormSchema[] = [
  {
    field: 'goodsName',
    component: 'Input',
    label: t('routes.material.goodsManagement_name'),
    labelWidth: 85,
    colProps: {
      span: 24,
    },
    dynamicDisabled:true
  },
  {
    field: 'goodsProperty2',
    component: 'Input',
    label: t('供应商'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled:true
  },
  {
    field: 'goodsProperty1',
    component: 'Input',
    label: t('批号'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled:true
  },
  {
    field: 'goodsCode',
    component: 'Input',
    label: t('料号'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled:true
  },
  {
    field: 'goodsNumber',
    component: 'Input',
    label: t('数量'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled:true
  },
  {
    field: 'endCode',
    component: 'Input',
    //required:true,
    label: t('出库位置'),
    labelWidth: 85,
    colProps: {
      span: 24,
    },
  },
];


/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params:PageStorageBoxDetailByOrderandGoods
  ): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrderPC(params);
}

export async function getDetaiTableListAsync(
  params:PageStorageBoxDetailByOrderandGoods
  ): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrderdetailPC(params);
}
/**
 * 编辑用户
 * @param param0
 */
export async function createGoodsOut({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createGoodsOut(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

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