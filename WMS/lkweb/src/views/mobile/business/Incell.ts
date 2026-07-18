import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  StorageBoxsServiceProxy,
  CreateStorageBoxDto,
  PagingStorageBoxDetailByCodeInput,
  StorageBoxDetailDtoPagedResultDto,
  DeleteStorageBoxDetailInput,
  GoodssServiceProxy,
  PagingGoodsListInput,
  GoodsDto,
  GoodsDtoPagedResultDto,
  GoodsSelectDto,
  BindGoodssInput,
  StockTasksServiceProxy,
  CreateBindBoxStockTaskDto,
  CreateStockTaskDto,
  StockTaskDto,
  PlansServiceProxy,
  GoodsInBo,GetDefaultLocationServiceProxy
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
    title: t('物料规格'),
    dataIndex: 'goodsSpec',
    width: 110,
  },
  {
    title: t('品牌'),
    dataIndex: 'goodsBand',
    width: 110,
  },
  {
    title: t('routes.warehouse.storageBoxDetailManagement_goodsBatchNo'),
    dataIndex: 'goodsBatchNo',
    edit: true,
    editable: true,
    width: 110,
  },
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
    title: t('单位'),
    dataIndex: 'goodsUnits',
    width: 50,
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
    field: 'billCode',
    label: t('单据条码'),
    component: 'Input',
    colProps: { span: 12 },
    slot: 'scanbill',
  },
  {
    field: 'boxCode',
    label: t('容器条码'),
    component: 'Input',
    colProps: { span: 12 },
    slot: 'scanbox',
  },
  {
    field: 'goodsCode',
    label: t('料号'),
    component: 'Input',
    colProps: { span: 8 },
    slot: 'custom',
  },
  {
    field: 'goodsName',
    component: 'Input',
    label: t('物料名称&规格'),
    helpMessage: ['ApiSelect组件', '输入关键词搜索,使用&进行组合查询'],
    // required: true,
    slot: 'remoteSearch',
    labelWidth: 120,
    colProps: {
      span: 8,
    },
    defaultValue: '0',
  },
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
export async function getTableListAsync2(
  params: PagingGoodsListInput
): Promise<GoodsDtoPagedResultDto> {
  const _goodssServiceProxy = new GoodssServiceProxy();
  return _goodssServiceProxy.page(params);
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

export async function putShelfBeforeTestAsync(params: PutShelfBeforeTestInput[]): Promise<void> {
  // console.log(params);
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.putShelfBeforeTest(params);
}

export async function getGoodsByCodeAsync(params: string): Promise<GoodsInBox[]> {
  const _goodssApisServiceProxy = new StorageBoxsServiceProxy();
  return await _goodssApisServiceProxy.getListByScanGoodsCode(params);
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
  params: CreateStorageBoxDto
): Promise<GoodsInBox[]> {
  // console.log(params);
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.getListByScanBoxCode(params);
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
/**
 * 创建ctu入库
 * @param params
 * @returns
 */
export async function createCTUIn(params: CreateStockTaskDto): Promise<StockTaskDto> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createCTUIn(params);
}
/**
 * 热翻空箱入大输送线上层（后端 F006，终点 92-1-2）
 */
export async function createHotFlipEmptyBoxToUpperBigConveyor(params: CreateStockTaskDto): Promise<StockTaskDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createHotFlipEmptyBoxToUpperBigConveyor(params);
}

//根据入库单据获取物料信息
export async function getMatListByScanOrderNo(params: string): Promise<GoodsInBox[]> {
  // console.log(params);
  const _stockTasksServiceProxy = new PlansServiceProxy();
  return await _stockTasksServiceProxy.getMatListByScanOrderNo(params);
}

/**
 * 根据默认点位名称获取默认库位码
 * @param params
 * @returns
 */
export async function getlocationcode(
  params: string
): Promise<string> {
  const _getDefaultLocationServiceProxy = new GetDefaultLocationServiceProxy();
  return await _getDefaultLocationServiceProxy.getDefaultLocation(params);
}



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
  supplierCode:string | undefined;
  dataCode:string | undefined;
  ProcessNo:string | undefined;
  capacity:number | undefined;
}
