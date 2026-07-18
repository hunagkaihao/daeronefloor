import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  AgvCallBackRequest,
  AgvTasksServiceProxy,
  PagingAgvTaskListInput,
  AgvTaskDtoPagedResultDto,
  IdIntInput,
  AgvTaskStatus,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';

import { useI18n } from '/@/hooks/web/useI18n';
import { SelectItem } from '/@/utils/SelectItem';
const { t } = useI18n();
const [openFullLoading, closeFullLoading] = useLoading({
  tip: 'Loading...',
});

export const agvTaskStatusselectItem: SelectItem[] = [
  {
    label: '已创建',
    value: AgvTaskStatus[AgvTaskStatus.Created],
    key: AgvTaskStatus.Created,
  },
  {
    label: '等待执行',
    value: AgvTaskStatus[AgvTaskStatus.WaitingContinue],
    key: AgvTaskStatus.WaitingContinue,
  },
  {
    label: '任务开始',
    value: AgvTaskStatus[AgvTaskStatus.TaskStart],
    key: AgvTaskStatus.TaskStart,
  },
  {
    label: '执行中',
    value: AgvTaskStatus[AgvTaskStatus.Executing],
    key: AgvTaskStatus.Executing,
  },
  {
    label: '出储位',
    value: AgvTaskStatus[AgvTaskStatus.CellOut],
    key: AgvTaskStatus.CellOut,
  },
  {
    label: '已取消',
    value: AgvTaskStatus[AgvTaskStatus.Cancel],
    key: AgvTaskStatus.Cancel,
  },
  {
    label: '已完成',
    value: AgvTaskStatus[AgvTaskStatus.Complete],
    key: AgvTaskStatus.Complete,
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.stockTask.agvTaskManagement_reqCode'),
    dataIndex: 'id',
    width: 100,
  },
  {
    title: t('出入库任务编号'),
    dataIndex: 'stockTaskId',
    width: 150,
  },
  {
    title: t('任务类型'),
    dataIndex: 'taskTyp',
    width: 100,
  },
  
  // {
  //   title: t('routes.stockTask.agvTaskManagement_agvCode'),
  //   dataIndex: 'agvCode',
  //   width: 100,
  // },
  {
    title: t('开始站点'),
    dataIndex: 'startPositionCode',
    width: 100,
  },
  {
    title: t('结束站点'),
    dataIndex: 'endPositionCode',
    width: 100,
  },
  {
    title: t('routes.stockTask.agvTaskManagement_agvTaskStatus'),
    dataIndex: 'agvTaskStatus',
    customRender: ({ text }) => {
      return agvTaskStatusselectItem.filter((f) => f.key == text)[0].label;
    },
    width: 100,
  },
  {
    title: t('routes.stockTask.agvTaskManagement_reqTime'),
    dataIndex: 'reqTime',
    width: 150,
  },
  {
    title: t('routes.stockTask.agvTaskManagement_creationTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.stockTask.agvTaskManagement_reqCode'),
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
    field: 'agvTaskStatus',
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
    field: 'reqCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_reqCode'),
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
    field: 'clientCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_clientCode'),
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
    field: 'podCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_podCode'),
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
    field: 'reqCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_reqCode'),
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
    field: 'clientCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_clientCode'),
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
    field: 'podCode',
    component: 'Input',
    label: t('routes.stockTask.agvTaskManagement_podCode'),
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
  params: PagingAgvTaskListInput
): Promise<AgvTaskDtoPagedResultDto> {
  const _agvTasksServiceProxy = new AgvTasksServiceProxy();
  return _agvTasksServiceProxy.page(params);
}

/**
 * 创建书籍
 * @param param0
 */
export async function createAgvTaskAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _agvTasksServiceProxy = new AgvTasksServiceProxy();
  await _agvTasksServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteAgvTaskAsync({ id, reload }) {
  try {
    const _agvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _agvTasksServiceProxy.delete(request);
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
export async function updateAgvTaskAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _agvTasksServiceProxy = new AgvTasksServiceProxy();
  await _agvTasksServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}

export async function taskCompletedAsync({ id, reload }) {
  try {
    const _AgvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    let request:number;
    request = id;
    await _AgvTasksServiceProxy.setAsCompleted(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
export async function executeTaskAsync({ id, reload }) {
  try {
    const _AgvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    let request:number;
    request = id;
    await _AgvTasksServiceProxy.setAsExecuting(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
export async function cancleTaskAsync({ id, reload }) {
  try {
    const _AgvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    let request:number;
    request = id;
    await _AgvTasksServiceProxy.setAsCancel(request,true);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}

export async function ctucallBack({ agvTaskId, reload }) {
  try {
    const _AgvTasksServiceProxy = new AgvTasksServiceProxy();
    openFullLoading();
    let request=new AgvCallBackRequest();
    request.method = 'taskFinish';
    request.taskCode = agvTaskId
    await _AgvTasksServiceProxy.ctuCallback(request);
    closeFullLoading();
    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {
    closeFullLoading();
  }
}
