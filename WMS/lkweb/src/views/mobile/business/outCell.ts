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
  StorageBoxDetailDto,
  PageStorageBoxDetailByOrderandGoods,
  GoodsOutDto,
  CreateCTUTransferDto,
  CreatePreCallTaskDto,
  PreCallTaskDto,
  PagingUncompletedPreCallTaskInput,
  PreCallTaskDtoPagedResultDto,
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
  {
    title: t('库位'),
    dataIndex: 'cellCode',
    width: 60,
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

export async function rclfdCreateGoodsOut(params: GoodsOutDto): Promise<void> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.rclfdcreateGoodsOut(params);
}

/** 地面缓存区出库（任务类型 GrdCacheAreaStockOut，POST /StockTasks/createGroundCacheAreaGoodsOut） */
export async function grdCacheAreaStockOut(params: GoodsOutDto): Promise<void> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createGroundCacheAreaGoodsOut(params);
}

export async function createRKMGoodsOut(params: GoodsOutDto): Promise<void> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createRKMGoodsOut(params);
}

export async function createGoodsOut2(params: GoodsOutDto): Promise<void> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createGoodsOut2(params);
}

export async function getCustomTableList(params:PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrder(params);
}

export async function getCustomTableListForLailiao(params:PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrderForLailiao(params);
}

/** 提交前 FIFO 辅助：pageSize 固定，不参与表格展示 */
export const LAILIAO_FIFO_CHECK_PAGE_SIZE = 1000;

/** 地面热翻斗：拉取未完成预叫料任务时的分页大小（与 FIFO 窗口一致便于一次尽量拉全） */
export const GROUND_PRECALL_UNCOMPLETED_PAGE_SIZE = 1000;

const MATERIAL_CONTAINER_KEY_SEP = '\u0001';

/**
 * 地面 precalltaskground 未完成任务的「料号+容器」键集合（仅 WaitingExecute / Executing，接口已排除 Completed）。
 * 用于 FIFO 校验：这些容器已在预叫料队列中，库存列表可能仍存在，不应再要求勾选。
 */
export function buildMaterialContainerKeysFromGroundPreCallTasks(
  tasks: PreCallTaskDto[],
): Set<string> {
  const keys = new Set<string>();
  for (const t of tasks) {
    const m = (t.materialCode ?? '').trim();
    const c = (t.containerCode ?? '').trim();
    if (!m || !c) continue;
    keys.add(`${m}${MATERIAL_CONTAINER_KEY_SEP}${c}`);
  }
  return keys;
}

/** 分页拉取全部未完成地面预叫料任务（单页最多 {@link GROUND_PRECALL_UNCOMPLETED_PAGE_SIZE} 条，多页自动续拉） */
export async function getAllUncompletedGroundPreCallTasksForFifo(): Promise<PreCallTaskDto[]> {
  const acc: PreCallTaskDto[] = [];
  let pageIndex = 1;
  const proxy = new StorageBoxDetailsServiceProxy();
  const maxPages = 100;
  while (pageIndex <= maxPages) {
    const input = new PagingUncompletedPreCallTaskInput();
    input.pageIndex = pageIndex;
    input.pageSize = GROUND_PRECALL_UNCOMPLETED_PAGE_SIZE;
    const res = await proxy.getUncompletedGroundPreCallTasks(input);
    const items = res.items ?? [];
    acc.push(...items);
    if (items.length < GROUND_PRECALL_UNCOMPLETED_PAGE_SIZE) break;
    if (res.totalCount != null && acc.length >= res.totalCount) break;
    pageIndex += 1;
  }
  return acc;
}

export async function getGroundPreCallCommittedMaterialContainerKeys(): Promise<Set<string>> {
  const tasks = await getAllUncompletedGroundPreCallTasksForFifo();
  return buildMaterialContainerKeysFromGroundPreCallTasks(tasks);
}

/** 批次字符串排序：a 是否早于 b（与 localeCompare numeric 一致） */
export function isBatchEarlier(a: string | undefined, b: string | undefined): boolean {
  const sa = (a ?? '').trim();
  const sb = (b ?? '').trim();
  if (!sa || !sb) return false;
  return sa.localeCompare(sb, undefined, { numeric: true, sensitivity: 'base' }) < 0;
}

/** 在给定库存行集合内是否存在「同料号且批次早于选中行」的记录（可与表格分页无关） */
export function hasEarlierBatchSameMaterialAmongRows(
  selected: StorageBoxDetailDto[],
  inventoryRows: StorageBoxDetailDto[],
): boolean {
  for (const sel of selected) {
    const code = sel.goodsCode;
    const selBatch = sel.goodsProperty1;
    if (!code) continue;
    for (const row of inventoryRows) {
      if (row.id === sel.id) continue;
      if (row.goodsCode !== code) continue;
      if (isBatchEarlier(row.goodsProperty1, selBatch)) return true;
    }
  }
  return false;
}

/**
 * 地面热翻斗多选：在 fifoRows 窗口内，同一料号下若存在「批次早于某条已选行」的库存行未被勾选，则不允许提交。
 * 更早批次在窗口内已全部勾选时，可同时勾选后一批次。
 * 已通过 getUncompletedGroundPreCallTasks 进入队列（待执行/执行中）的料号+容器，仍可能出现在库存列表中，不计入「未勾选的更早批次」拦阻。
 */
export function hasEarlierBatchRowsNotSelected(
  selected: StorageBoxDetailDto[],
  fifoRows: StorageBoxDetailDto[],
  /** 已在地面预叫料队列中的「料号+容器」，不视为待勾选的更早批次拦阻 */
  committedMaterialContainerKeys?: Set<string>,
): boolean {
  const selectedIds = new Set(selected.map((s) => s.id));
  const committed = committedMaterialContainerKeys;
  for (const sel of selected) {
    const codeTrim = (sel.goodsCode ?? '').trim();
    const selBatch = sel.goodsProperty1;
    if (!codeTrim) continue;
    for (const row of fifoRows) {
      if (row.id === sel.id) continue;
      if ((row.goodsCode ?? '').trim() !== codeTrim) continue;
      if (!isBatchEarlier(row.goodsProperty1, selBatch)) continue;
      const box = (row.storageBoxBarcode ?? '').trim();
      if (committed && committed.size > 0 && box) {
        const rowKey = `${codeTrim}${MATERIAL_CONTAINER_KEY_SEP}${box}`;
        if (committed.has(rowKey)) continue;
      }
      if (!selectedIds.has(row.id)) return true;
    }
  }
  return false;
}

export async function getCustomTableListForLailiaoFifoWindow(goodsCode: string): Promise<StorageBoxDetailDto[]> {
  const params = new PageStorageBoxDetailByOrderandGoods();
  params.pageIndex = 1;
  params.pageSize = LAILIAO_FIFO_CHECK_PAGE_SIZE;
  params.goodsCode = goodsCode?.trim() || undefined;
  const res = await getCustomTableListForLailiao(params);
  return res.items ?? [];
}

/** 基准面叫料 pageByOrder（热处理）：同上，仅提交前 FIFO 判断 */
export async function getCustomTableListFifoWindow(goodsCode: string): Promise<StorageBoxDetailDto[]> {
  const params = new PageStorageBoxDetailByOrderandGoods();
  params.pageIndex = 1;
  params.pageSize = LAILIAO_FIFO_CHECK_PAGE_SIZE;
  params.goodsCode = goodsCode?.trim() || undefined;
  const res = await getCustomTableList(params);
  return res.items ?? [];
}

export async function getCustomTableList2(params:PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.getCacheLineStock();
}

/** 地面缓存位 93-1-1～93-6-1 */
export async function getCustomTableListGroundCache(_params: PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> {
  const _proxy = new StorageBoxDetailsServiceProxy();
  return await _proxy.getGroundCacheStock();
}
// 出库到待热处理区
export async function createGoodsOutHotWait(params: GoodsOutDto): Promise<void> {
  // console.log(params);
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  return await _stockTasksServiceProxy.createGoodsOutToTrans(params);
}

// 创建CTU移库任务
export async function createCTUTransfer(boxCode: string): Promise<StockTaskDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  const params = new CreateCTUTransferDto();
  params.boxCode = boxCode;
  return await _stockTasksServiceProxy.createCTUTransfer(params);
}

/** 地面热翻斗备料建单 */
export async function createGroundHotFlipperPrepare(boxCode: string): Promise<StockTaskDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  const params = new CreateCTUTransferDto();
  params.boxCode = boxCode;
  return await _stockTasksServiceProxy.createGroundHotFlipperPrepare(params);
}

// 创建缓存备料快空满交换
export async function createHCKMTransfer(boxCode: string): Promise<StockTaskDto> {
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  const params = new CreateCTUTransferDto();
  params.boxCode = boxCode;
  return await _stockTasksServiceProxy.createHCKMTransfer(params);
}

// 批量添加预叫料任务
export async function addPreCallTasks(params: CreatePreCallTaskDto[]): Promise<PreCallTaskDto[]> {
  const _storageBoxDetailsServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _storageBoxDetailsServiceProxy.addPreCallTasks(params);
}

// 地面缓存：批量添加预叫料任务
export async function addGroundCachePreCallTasks(params: CreatePreCallTaskDto[]): Promise<PreCallTaskDto[]> {
  const _storageBoxDetailsServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _storageBoxDetailsServiceProxy.addGroundCachePreCallTasks(params);
}

// 分页获取未完成的预叫料任务列表
export async function getUncompletedPreCallTasks(params: PagingUncompletedPreCallTaskInput): Promise<PreCallTaskDtoPagedResultDto> {
  const _storageBoxDetailsServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _storageBoxDetailsServiceProxy.getUncompletedPreCallTasks(params);
}

// 地面缓存：分页获取未完成的预叫料任务列表
export async function getUncompletedGroundPreCallTasks(params: PagingUncompletedPreCallTaskInput): Promise<PreCallTaskDtoPagedResultDto> {
  const _storageBoxDetailsServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _storageBoxDetailsServiceProxy.getUncompletedGroundPreCallTasks(params);
}

// 删除地面缓存位预叫料任务
export async function deletePreCallTaskGround(id: number): Promise<void> {
  const _storageBoxDetailsServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _storageBoxDetailsServiceProxy.deletePreCallTaskGround(id);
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
