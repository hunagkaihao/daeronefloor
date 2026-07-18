import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  TestSitesServiceProxy,
  PagingTestSiteListInput,
  TestSiteDtoPagedResultDto,
  IdIntInput,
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
    title: t('检校部门'),
    dataIndex: 'testDepartment',
  },
  {
    title: t('检校点名称'),
    dataIndex: 'testSiteName',
  },
  {
    title: t('检校点位置'),
    dataIndex: 'testSitePosition',
  },

  {
    title: t('站台编号'),
    dataIndex: 'stationCode',
  },
  {
    title: t('创建时间'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('检校点名称'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'testDepartment',
    component: 'Input',
    label: t('检校部门'),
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
    field: 'testSiteName',
    component: 'Input',
    label: t('检校点名称'),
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
    field: 'testSitePosition',
    component: 'Input',
    label: t('检校点位置'),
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
    field: 'stationCode',
    component: 'Input',
    label: t('站台编号'),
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
    field: 'testDepartment',
    component: 'Input',
    label: t('检校部门'),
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
    field: 'testSiteName',
    component: 'Input',
    label: t('检校点名称'),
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
    field: 'testSitePosition',
    component: 'Input',
    label: t('检校点位置'),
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
    field: 'stationCode',
    component: 'Input',
    label: t('站台编号'),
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
  params: PagingTestSiteListInput
): Promise<TestSiteDtoPagedResultDto> {
  const _testSitesServiceProxy = new TestSitesServiceProxy();
  return _testSitesServiceProxy.page(params);
}

/**
 * 创建书籍
 * @param param0
 */
export async function createTestSiteAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _testSitesServiceProxy = new TestSitesServiceProxy();
  await _testSitesServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteTestSiteAsync({ id, reload }) {
  try {
    const _testSitesServiceProxy = new TestSitesServiceProxy();
    openFullLoading();
    const request = new IdIntInput();
    request.id = id;
    await _testSitesServiceProxy.delete(request);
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
export async function updateTestSiteAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _testSitesServiceProxy = new TestSitesServiceProxy();
  await _testSitesServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
