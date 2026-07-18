import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  ChecksServiceProxy,
  PagingCheckListInput,
  CheckDtoPagedResultDto,
  PagingCheckDetailInput,
  CheckDetailDtoPagedResultDto,
  IdIntInput,
  UpdateCheckDetailDto,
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
    title: t('routes.check.checkManagement_checkCode'),
    dataIndex: 'checkCode',
  },
  {
    title: t('routes.check.checkManagement_checkType'),
    dataIndex: 'checkType',
  },
  {
    title: t('routes.check.checkManagement_areaCode'),
    dataIndex: 'areaCode',
  },
  {
    title: t('routes.check.checkManagement_checkStatus'),
    dataIndex: 'checkStatus',
  },
  {
    title: t('routes.check.checkManagement_creationTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const tableDetailColumns: BasicColumn[] = [
  {
    title: t('routes.check.checkManagement_stockBarcode'),
    dataIndex: 'stockBarcode',
  },
  {
    title: t('routes.check.checkManagement_cellName'),
    dataIndex: 'cellName',
  },
  {
    title: t('routes.warehouse.goodsManagement_goodsCode'),
    dataIndex: 'goodsCode',
  },
  {
    title: t('routes.warehouse.goodsManagement_name'),
    dataIndex: 'goodsName',
  },
  {
    title: t('routes.check.checkManagement_account'),
    dataIndex: 'account',
  },
  {
    title: t('routes.check.checkManagement_realAmount_1'),
    dataIndex: 'realAmount_1',
    edit: true,
    editable: true,
    editRule: true,
    editComponent: 'InputNumber',
  },
  {
    title: t('routes.check.checkManagement_profitLossAmount'),
    dataIndex: 'profitLossAmount',
  },
  {
    title: t('routes.check.checkManagement_creationTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.check.checkManagement_checkCode'),
    component: 'Input',
    colProps: { span: 6 },
  },
  {
    field: 'time',
    component: 'RangePicker',
    label: '创建时间:',
    labelWidth: 80,
    colProps: { span: 6 },
    defaultValue: [moment().subtract(7, 'days'), moment().add(1, 'days')],
  },
  {
    field: 'checkStatus',
    component: 'Select',
    label: t('任务状态'),
    labelWidth: 130,
    defaultValue: 'All', //设置默认值
    required: true,
    colProps: {
      span: 6,
    },
    componentProps: {
      //设置选项值
      options: [
        {
          label: 'All',
          value: 'All',
        },
        {
          label: 'Cancel',
          value: 'Cancel',
        },
        {
          label: 'Executing',
          value: 'Executing',
        },
        {
          label: 'Complete',
          value: 'Complete',
          // key: 2,
        },
      ],
      //disabled: true,
    },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'areaCode',
    component: 'Input',
    label: t('routes.check.checkManagement_areaCode'),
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
  params: PagingCheckListInput
): Promise<CheckDtoPagedResultDto> {
  const _checksServiceProxy = new ChecksServiceProxy();
  return _checksServiceProxy.page(params);
}

/**
 * 分页明细列表
 * @param params
 * @returns
 */
export async function getDetaiTableListAsync(
  params: PagingCheckDetailInput
): Promise<CheckDetailDtoPagedResultDto> {
  const _checksServiceProxy = new ChecksServiceProxy();
  return _checksServiceProxy.pageDetail(params);
}

export async function createCheckPlanAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _checksServiceProxy = new ChecksServiceProxy();
  await _checksServiceProxy.createWithArea(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

export async function executeCheckPlanAsync({ id, reload }) {
  try {
    const _checksServiceProxy = new ChecksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _checksServiceProxy.checkExecute(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function cancelPlanAsync({ id, reload }) {
  try {
    const _checksServiceProxy = new ChecksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _checksServiceProxy.delete(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function updateRealAmountAsync(params: UpdateCheckDetailDto): Promise<void> {
  const _checksServiceProxy = new ChecksServiceProxy();
  return _checksServiceProxy.updateRealAmount(params);
}
