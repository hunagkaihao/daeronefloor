import { h } from 'vue';
import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import {
  GoodssServiceProxy,
  StockTasksServiceProxy,
  PageStorageBoxDetailByOrderandGoods,
  StorageBoxDetailDtoPagedResultDto,
  StorageBoxDetailsServiceProxy,
  GoodsStatus,
  PagingStorageBoxListInput,
  StorageBoxDtoPagedResultDto,
  StorageBoxsServiceProxy,
  DeleteInventoryByBoxCodeInput,
  ResultRcljZmcallPCDtoPagedResultDto,
  RcljZmcallPCDto,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
import moment from 'moment';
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
export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.material.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
    width: 120,
  },
  {
    title: t('routes.material.goodsManagement_name'),
    dataIndex: 'goodsName',
    ellipsis: false,
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
    width: 80,
  },
  {
    title: t('批号'),
    dataIndex: 'goodsProperty1',
    width: 90,
  },
  {
    title: t('数量'),
    dataIndex: 'goodsNumber',
    width: 100,
  },
  {
    title: t('质量(公斤)'),
    dataIndex: 'quantity',
    width: 100,
  },
];

export const tableColumns2: BasicColumn[] = [
  {
    title: t('容器编号'),
    dataIndex: 'boxCode',
    width: 80,
  },
  {
    title: t('货位'),
    dataIndex: 'cellCode',
    width: 80,
  }, {
    title: t('料号'),
    dataIndex: 'goodsCode',
    width: 120,
  }, {
    title: t('料名称'),
    dataIndex: 'goodsName',
    width: 300,
  },
  {
    title: t('工序状态'),
    dataIndex: 'processStatusCode',
    width: 80,
    customRender: ({ text, record }) => renderJzmStatusCell(text, record),
  },
  {
    title: t('物料状态'),
    dataIndex: 'materialStatusCode',
    width: 90,
    customRender: ({ text, record }) => renderJzmStatusCell(text, record),
  },
  {
    title: t('供应商'),
    dataIndex: 'goodsProperty2',
    width: 100,
  },
  {
    title: t('批号'),
    dataIndex: 'goodsProperty1',
    width: 100,
  },
  {
    title: t('数量'),
    dataIndex: 'number',
    width: 100,
  },
  {
    title: t('质量(公斤)'),
    dataIndex: 'quantity',
    width: 100,
  },
  {
    title: t('时间'),
    dataIndex: 'createTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
    width: 150,
  },
];

type TableDataType = {
  key: string;
  name: string;
  creationTime: number;
  address: string;
};

/** 进界面（JZM）列表：物料状态非「待检」时工序/物料状态列高亮为绿色，且可叫料 */
const JZM_MATERIAL_PENDING_INSPECTION = '待检';

function jzmMaterialStatusText(record: { materialStatusCode?: string | null }): string {
  const s = record.materialStatusCode;
  return s == null ? '' : String(s).trim();
}

/** 物料状态不为「待检」时可叫料、状态列绿色高亮 */
export function canJzmCallMaterial(record: { materialStatusCode?: string | null }): boolean {
  return jzmMaterialStatusText(record) !== JZM_MATERIAL_PENDING_INSPECTION;
}

function jzmHighlightStatusCellStyle(highlight: boolean) {
  if (!highlight) return undefined;
  return {
    display: 'inline-block',
    padding: '2px 8px',
    borderRadius: '4px',
    background: '#52c41a',
    color: '#fff',
  } as const;
}

function renderJzmStatusCell(text: unknown, record: { materialStatusCode?: string | null }) {
  const highlight = canJzmCallMaterial(record);
  const display = text != null && String(text).trim() !== '' ? String(text) : '—';
  return h('span', { style: jzmHighlightStatusCellStyle(highlight) }, display);
}

/** 搜索项限制宽度，避免输入框拉满整列 */
const jzmFieldWidth = (maxPx: number) => ({
  style: { maxWidth: `${maxPx}px`, width: '100%' },
});

/** 第一行 4+4+4+4+2+2+4=24；第二行 5+4+4+5 + 操作列6=24；表单项均限制 maxWidth */
export const searchFormSchema2: FormSchema[] = [
  {
    field: 'processStatus',
    label: '工序状态',
    component: 'Select',
    componentProps: {
      options: [
        { label: '来料', value: '来料' },
        { label: '热处理', value: '热处理' },
        { label: '基准面', value: '基准面' },
      ],
      ...jzmFieldWidth(118),
    },
    colProps: { span: 4 },
  },
  {
    field: 'materialstatus',
    label: '物料状态',
    component: 'Select',
    componentProps: {
      options: [
        { label: '待检', value: '待检' },
        { label: '合格', value: '合格' },
        { label: '让步接收', value: '让步接收' },
      ],
      ...jzmFieldWidth(118),
    },
    colProps: { span: 4 },
  },
  {
    field: 'boxCode',
    label: t('容器编号'),
    component: 'Input',
    colProps: { span: 4 },
    componentProps: {
      placeholder: t('容器编号'),
      autocomplete: 'off',
      ...jzmFieldWidth(140),
    },
  },
  {
    field: 'cellCode',
    label: t('所在货位'),
    component: 'Input',
    colProps: { span: 4 },
    componentProps: {
      placeholder: t('货位'),
      autocomplete: 'off',
      ...jzmFieldWidth(140),
    },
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
    colProps: { span: 2 },
  },
  {
    field: 'goodsCode',
    label: t('料号'),
    component: 'Input',
    colProps: { span: 4 },
    componentProps: {
      autocomplete: 'off',
      ...jzmFieldWidth(132),
    },
  },
  {
    field: 'filter',
    label: t('二维码'),
    component: 'Input',
    colProps: { span: 5 },
    componentProps: {
      autocomplete: 'off',
      ...jzmFieldWidth(240),
    },
  },
  {
    field: 'goodsProperty1',
    label: t('批号'),
    component: 'Input',
    colProps: { span: 4 },
    componentProps: {
      autocomplete: 'off',
      ...jzmFieldWidth(120),
    },
  },
  {
    field: 'goodsProperty2',
    label: t('供应商'),
    component: 'Input',
    colProps: { span: 4 },
    componentProps: {
      autocomplete: 'off',
      ...jzmFieldWidth(128),
    },
  },
  {
    field: 'goodsName',
    label: t('品名'),
    component: 'Input',
    colProps: { span: 5 },
    componentProps: {
      autocomplete: 'off',
      ...jzmFieldWidth(200),
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('二维码'),
    component: 'Input',
    colProps: { span: 3 },
    //slot: 'qrCode',
  },
  {
    field: 'goodsCode',
    label: t('料号'),
    component: 'Input',
    colProps: { span: 4 },
    //slot: 'code',
  },
  {
    field: 'goodsProperty1',
    label: t('批号'),
    component: 'Input',
    colProps: { span: 4 },
    //slot: 'property1',
  },
  {
    field: 'goodsProperty2',
    label: t('供应商'),
    component: 'Input',
    colProps: { span: 4 },
    //slot:'property2'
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
  {
    field: 'goodsName',
    label: t('品名'),
    component: 'Input',
    colProps: { span: 6 },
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
    dynamicDisabled: true,
  },
  {
    field: 'goodsProperty2',
    component: 'Input',
    label: t('供应商'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },
  {
    field: 'goodsProperty1',
    component: 'Input',
    label: t('批号'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },
  {
    field: 'goodsCode',
    component: 'Input',
    label: t('料号'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },
  {
    field: 'boxCode',
    component: 'Input',
    label: t('容器'),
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

  {
    field: 'processStatusCode',
    component: 'Input',
    label: t('工序状态'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },

  {
    field: 'materialStatusCode',
    component: 'Input',
    label: t('物料状态'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },

  {
    field: 'outWarehouse',
    component: 'Input',
    label: t('调出仓库'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },

  {
    field: 'inWarehouse',
    component: 'Select',
    label: t('调入仓库'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: false,
    componentProps:{options: [
      { label: '热处理线边库', value: '热处理线边库' },
      { label: '基准面线边库', value: '基准面线边库' }
    ]}
    
  },
  {
    field: 'gh',
    component: 'Input',
    label: t('工号'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: false,
  },  {
    field: 'quantity',
    component: 'Input',
    label: t('质量'),
    labelWidth: 85,
    colProps: {
      span: 12,
    },
    dynamicDisabled: true,
  },

  
];


/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(params: PageStorageBoxDetailByOrderandGoods): Promise<StorageBoxDetailDtoPagedResultDto> 
{
  if (params.filter != '' && params.filter != undefined) {
    if (params.filter.length != 21 && params.filter.length != 25) {
      message.error('二维码违规无法正常识别');
    } else {
      params.goodsProperty1 = params.filter.slice(0, 6);
      params.goodsProperty2 = params.filter.slice(6, 10);
      params.goodsCode = params.filter.slice(12, 21);
    }
  }
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.pageByOrderPC(params);
}

export async function getTableListAsync3(): Promise<ResultRcljZmcallPCDtoPagedResultDto> 
{
  
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.getAllListStorageBoxDetail();
}

export async function getTableListAsync4(params: RcljZmcallPCDto): Promise<ResultRcljZmcallPCDtoPagedResultDto> 
{
  if (params.boxCode == undefined) {
    params.boxCode = '';
  }
  if (params.cellCode == undefined) {
    params.cellCode = '';
  }
  if (params.filter != '' && params.filter != undefined) {
    if (params.filter.length != 21 && params.filter.length != 25) {
      message.error('二维码违规无法正常识别');
    } else {
      params.goodsProperty1 = params.filter.slice(0, 6);
      params.goodsProperty2 = params.filter.slice(6, 10);
      params.goodsCode = params.filter.slice(12, 21);
    }
  }
  const _stockTasksServiceProxy = new StorageBoxDetailsServiceProxy();
  return await _stockTasksServiceProxy.getAllListStorageBoxDetailAsync2(params);
}







/**
 * 编辑用户
 * @param param0
 */
export async function createCTUOutlgp({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _stockTasksServiceProxy = new StockTasksServiceProxy();
  await _stockTasksServiceProxy.createCTUOutlgp(request);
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

export async function getTableListAsync2(params: PagingStorageBoxListInput): Promise<StorageBoxDtoPagedResultDto> {
  const _storageBoxsServiceProxy = new StorageBoxsServiceProxy();
  return await _storageBoxsServiceProxy.pageEmptyBoxs(params);
}

/** 按容器条码清空组盘库存（调用 /StorageBoxs/deleteInventoryByBoxCode） */
export async function deleteInventoryByBoxCodeAsync(storageBoxBarcode: string, deleteReason: string): Promise<void> {
  const proxy = new StorageBoxsServiceProxy();
  const body = new DeleteInventoryByBoxCodeInput();
  body.storageBoxBarcode = storageBoxBarcode.trim();
  body.deleteReason = deleteReason.trim();
  await proxy.deleteInventoryByBoxCode(body);
}
