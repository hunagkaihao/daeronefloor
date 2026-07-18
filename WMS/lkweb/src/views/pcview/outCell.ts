import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  StorageBoxsServiceProxy,
  StorageBoxDetailsServiceProxy,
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
  PickAssignInputDto,
  PickAssignOutputDto,
  PickAssignDto,
  GoodsInBox,
  PageStorageBoxDetailByOrderandGoods,
  GoodsOutDto,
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
    title: t('批次号'),
    dataIndex: 'goodsProperty1',
    width: 70,
    //fixed: 'left',
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
    width: 70,
  },
  {
    title: t('物料名称'),
    dataIndex: 'goodsSpec',
    ellipsis:false,
  },
  {
    title: t('料号'),
    dataIndex: 'goodsCode',
    width: 100,
  },
  {
    title: t('容器号'),
    dataIndex: 'storageBoxBarcode',
    width: 70,
  },
  
  // {
  //   title: t('物料名称'),
  //   dataIndex: 'goodsName',
  //   width: 110,
  //   // edit: true,
  //   // editable: true,
  // },
  // {
  //   title: t('镀层'),
  //   dataIndex: 'goodsConstProperty1',
  //   width: 110,
  // },
  {
    title: t('重量'),
    dataIndex: 'quantity',
    width: 60,
  },
  {
      title: t('routes.warehouse.shelfManagement_createTime'),
      dataIndex: 'creationTime',
      customRender: ({ text }) => {
        return moment(text).format('YYYY-MM-DD HH:mm:ss');
      },
    },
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
    field: 'order',
    component: 'Input',
    label: t('批次号'),
    //helpMessage: ['ApiSelect组件', '输入关键词搜索'],
    // required: true,
    //slot: 'remoteSearch',
    //labelWidth: 120,
    colProps: {
      span: 8,
    },
    //defaultValue: '0',
  },
  // {
  //   field: 'goodsCode',
  //   label: t('料号'),
  //   component: 'Input',
  //   colProps: { span: 8 },
  //   //slot: 'custom',
  // },
  // {
  //   field: 'boxCode',
  //   label: t('容器条码'),
  //   component: 'Input',
  //   colProps: { span: 8 },
  //   slot: 'scanbox',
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

export async function getGoodsByCode(params: string): Promise<GoodsInBox[]> {
  const _goodssApisServiceProxy = new StorageBoxsServiceProxy();
  return await _goodssApisServiceProxy.getListByScanGoodsCode(params);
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
 * 拣选分配
 * @param params
 * @returns
 */
export async function pickAssign(params: PickAssignInputDto): Promise<PickAssignOutputDto> {
  // console.log(params);
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.pickAssign(params);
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
 *创建拣选出库
 * @param params
 * @returns
 */
export async function createGoodsOut(params: GoodsOutDto): Promise<void> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createGoodsOut(params);
}

export async function getCustomTableList(params:PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrder(params);
}



export class DataItem {
  goodsId: number | undefined;
  goodsCode: string | undefined;
  goodsName: string | undefined;
  goodsSpec: string | undefined;
  goodsBand: string | undefined;
  goodsUnits: string | undefined;
  quantity: number | undefined;
  availableQty: number | undefined;
}

export class InterDataItem {
  boxCode: string | undefined;
  cellCode: string | undefined;
  goodsBatchNo: string | undefined;
  creationTime: Date | undefined;
  quantity: number | undefined;
}
