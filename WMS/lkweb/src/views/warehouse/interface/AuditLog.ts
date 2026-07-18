import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import { useI18n } from '/@/hooks/web/useI18n';
const { t } = useI18n();
import moment from 'moment';
import { ReceiveRestApisServiceProxy, 
  PagingReceiveRestApiListInput ,
  ReceiveRestApiDtoPagedResultDto,
  RestApiResultDto,
  SendRestApisServiceProxy,
  SendRestApiDtoPagedResultDto,
  MatBasicInfosDtoListRestApiReqDto,
  IntoOrderDtoListRestApiReqDto
} from '/@/services/ServiceProxies';
export const searchFormSchema: FormSchema[] = [
  {
    field: 'userName',
    label: t('请求类型'),
    component: 'Input',
    colProps: { span: 8 },
  },
  {
    field: 'time',
    component: 'RangePicker',
    label: t('routes.admin.audit_executeTime'),
    colProps: {
      span: 6,
    },
  },
];

export const tableColumns: BasicColumn[] = [
  // {
  //   title: t('routes.admin.tenant'),
  //   dataIndex: 'tenantName',
  //   width: 100,
  // },
  // {
  //   title: t('请求消息'),
  //   dataIndex: 'reqMsg',
  //   width: 100,
  // },
  {
    title: '请求类型',
    dataIndex: 'reqTyp',
    width: 150,
  },
  {
    title: '状态',
    dataIndex: 'rcptStatus',
    width: 150,
  },
  {
    title: '备注',
    dataIndex: 'data',
    width: 350,
  },
  {
    title: '创建时间',
    dataIndex: 'creationTime',
    width: 200,
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
  {
    title: '信息',
    dataIndex: 'msgFrom',
  },
  
];
/**
 * 分页列表
 * @param params
 * @returns
 */
export async function page(
  params: PagingReceiveRestApiListInput
  ) : Promise<ReceiveRestApiDtoPagedResultDto>{
  const _auditLogsServiceProxy = new ReceiveRestApisServiceProxy();
  return _auditLogsServiceProxy.page(params);
}
export async function sendpage(
  params: PagingReceiveRestApiListInput
  ) : Promise<SendRestApiDtoPagedResultDto>{
  const _auditLogsServiceProxy = new SendRestApisServiceProxy();
  return _auditLogsServiceProxy.page(params);
}

export async function syncMatBasicInfos(
  params: MatBasicInfosDtoListRestApiReqDto
  ) : Promise<RestApiResultDto>{
  //params.reqCode
  const _auditLogsServiceProxy = new ReceiveRestApisServiceProxy();
  return _auditLogsServiceProxy.syncMatBasicInfos(params);
}

export async function pushIntoOrder(
  params: IntoOrderDtoListRestApiReqDto
  ) : Promise<RestApiResultDto>{
  const _auditLogsServiceProxy = new ReceiveRestApisServiceProxy();
  return _auditLogsServiceProxy.pushIntoOrder(params);
}

