import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  StorageBoxsServiceProxy,
  PagingStorageBoxDetailByCodeInput,
  StorageBoxDetailDtoPagedResultDto,
  DeleteStorageBoxDetailInput,
  CreateCellDto,
  CellDto,
  CellsServiceProxy,
  StockTasksServiceProxy,
  CreateStockTaskDto,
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
    field: 'filter',
    label: t('routes.warehouse.shelfManagement_shelfCode'),
    component: 'Input',
    colProps: { span: 8 },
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

export async function createOffShelfOutAsync(params: CreateStockTaskDto): Promise<StockTaskDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createOffShelfOut(params);
}

export async function getByCellCodeAsync(params: CreateCellDto): Promise<CellDto> {
  const _cellsServiceProxy = new CellsServiceProxy();
  return await _cellsServiceProxy.getByCode(params);
}

export async function getCustomTableListAsync(): Promise<any> {
  const data = {
    items: demoData,
    totalCount: 2,
  };
  return data;
}

const demoData: tableData[] = [
  {
    goodsCode: 'G042501',
    goodsName: 'G042501',
    goodsSpec: 'G042501',
    testBeforeOrderNO: 'TB0425',
  },
  {
    goodsCode: 'G042502',
    goodsName: 'G042502',
    goodsSpec: 'G042502',
    testBeforeOrderNO: 'TB0425',
  },
];

export class tableData {
  goodsCode: string | undefined;
  goodsName: string | undefined;
  goodsSpec: string | undefined;
  testBeforeOrderNO: string | undefined;
}
