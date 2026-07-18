import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  StorageBoxsServiceProxy,
  PutShelfBeforeTestInput,
  PagingStorageBoxDetailByCodeInput,
  StorageBoxDetailDtoPagedResultDto,
  DeleteStorageBoxDetailInput,
  GoodssServiceProxy,
  PagingGoodsListInput,
  GoodsDto,
  GoodsSelectDto,
  BindGoodssInput,
  StockTasksServiceProxy,
  CreateBindBoxStockTaskDto,
  StockTaskDto,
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
    title: t('物料Id'),
    dataIndex: 'goodsId',
    width: 0,
  },
  {
    title: t('料号'),
    dataIndex: 'goodsCode',
    width: 80,
  },
  {
    title: t('物料名称'),
    dataIndex: 'goodsName',
    width: 110,
    // edit: true,
    // editable: true,
  },
  {
    title: t('规格'),
    dataIndex: 'goodsSpec',
    width: 110,
  },
  {
    title: t('镀层'),
    dataIndex: 'goodsBand',
    width: 110,
  },
  // {
  //   title: t('routes.warehouse.storageBoxDetailManagement_goodsBatchNo'),
  //   dataIndex: 'goodsBatchNo',
  //   edit: true,
  //   editable: true,
  //   width: 110,
  // },
  {
    title: t('组盘数量'),
    dataIndex: 'quantity',
    edit: true,
    editable: true,
    editRule: true,
    editComponent: 'InputNumber',
    width: 110,
  },
  {
    title: t('批次号'),
    dataIndex: 'goodsProperty1',
    edit: true,
    editable: true,
    editRule: true,
    //editComponent: 'InputNumber',
    width: 110,
  },
  // {
  //   title: t('单位'),
  //   dataIndex: 'goodsUnits',
  //   width: 50,
  // },
  // {
  //   title: t('流转单号'),
  //   dataIndex: 'position',
  //   width: 100,
  // },
  // {
  //   title: t('routes.warehouse.shelfManagement_createTime'),
  //   dataIndex: 'creationTime',
  //   customRender: ({ text }) => {
  //     return moment(text).format('YYYY-MM-DD HH:mm:ss');
  //   },
  // },
];

export const finishTableColumns: BasicColumn[] = [
  {
    title: t('流转单'),
    dataIndex: 'testBeforeOrderNO',
    width: 80,
  },
  {
    title: t('唯一码'),
    dataIndex: 'goodsCode',
    width: 80,
  },
  {
    title: t('仪器名称'),
    dataIndex: 'goodsName',
    width: 110,
  },
  // {
  //   title: t('流转单号'),
  //   dataIndex: 'position',
  //   width: 100,
  // },
  // {
  //   title: t('routes.warehouse.shelfManagement_createTime'),
  //   dataIndex: 'creationTime',
  //   customRender: ({ text }) => {
  //     return moment(text).format('YYYY-MM-DD HH:mm:ss');
  //   },
  // },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'boxCode',
    label: t('容器条码'),
    component: 'Input',
    colProps: { span: 24 },
    slot: 'scanbox',
  },
  {
    field: 'goodsCode',
    label: t('料号'),
    component: 'Input',
    colProps: { span: 8 },
    slot: 'custom',
  },
  // {
  //   field: 'goodsName',
  //   component: 'Input',
  //   label: t('物料名称&规格'),
  //   helpMessage: ['ApiSelect组件', '输入关键词搜索,使用&进行组合查询'],
  //   // required: true,
  //   slot: 'remoteSearch',
  //   labelWidth: 120,
  //   colProps: {
  //     span: 8,
  //   },
  //   defaultValue: '0',
  // },
];

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingStorageBoxDetailByCodeInput
): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.pageBoxDetailsByCode(params);
}

export async function deleteStorageBoxDetailAsync({ id, storageBoxCode, reloadFinish }) {
  try {
    const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
    openFullLoading();
    const request = new DeleteStorageBoxDetailInput();
    request.id = id;
    request.storageBoxCode = storageBoxCode;
    await _storageBoxsServiceProxy.deleteDetail(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reloadFinish();
  } catch (error) {
    closeFullLoading();
  }
}



export async function getGoodsByCodeAsync(params: PagingGoodsListInput): Promise<GoodsDto> {
  const _goodssApisServiceProxy = new GoodssServiceProxy();
  return await _goodssApisServiceProxy.findByCode(params);
}

export async function getSelectOptionsAsync(
  params: PagingGoodsListInput
): Promise<GoodsSelectDto[]> {
  const _goodssApisServiceProxy = new GoodssServiceProxy();
  return await _goodssApisServiceProxy.getSelectOptions(params);
}

/**
 * 根据容器条码获取清单
 * @param params
 * @returns
 */
export async function pageBoxDetailsByCode(
  params: PagingStorageBoxDetailByCodeInput
): Promise<StorageBoxDetailDtoPagedResultDto> {
  // console.log(params);
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.pageBoxDetailsByCode(params);
}

export async function bindGoodss(params: BindGoodssInput): Promise<void> {
  // console.log(params);
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.bindGoodss(params);
}

/**
 * 创建组盘入库
 * @param params
 * @returns
 */
export async function createBindBoxIn(params: CreateBindBoxStockTaskDto): Promise<StockTaskDto> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createBindBoxIn(params);
}

export async function getCustomTableListAsync(): Promise<any> {
  const data = {
    items: demoData,
    totalCount: 2,
  };
  return data;
}

const demoData: DataItem[] = [
  {
    goodsId: 0,
    goodsCode: 'G042501',
    goodsName: 'G042501',
    goodsSpec: 'G042501',
    goodsBand: 'G042501',
    goodsBatchNo: '',
    quantity: 0,
    goodsUnits: '',
    goodsProperty1:"",
  },
  {
    goodsId: 1,
    goodsCode: 'G042502',
    goodsName: 'G042502',
    goodsSpec: 'G042502',
    goodsBand: 'G042502',
    goodsBatchNo: '',
    quantity: 0,
    goodsUnits: '',
    goodsProperty1:"",
  },
];

export class DataItem {
  goodsId: number | undefined;
  goodsCode: string | undefined;
  goodsName: string | undefined;
  goodsSpec: string | undefined;
  goodsBand: string | undefined;
  goodsBatchNo: string | undefined;
  quantity: number | undefined;
  goodsUnits: string | undefined;
  goodsProperty1:string | undefined;
}
