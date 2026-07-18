import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  // PagingUserListInput,
  // UsersServiceProxy,
  BooksServiceProxy,
  PagingBookListInput,
  BookDtoPagedResultDto,
  // IdentityUserDtoPagedResultDto,
  IdentityRoleDtoListResultDto,
  RolesServiceProxy,
  IdInput,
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
    title: t('routes.admin.bookManagement_name'),
    dataIndex: 'name',
  },

  {
    title: t('routes.admin.bookManagement_type'),
    dataIndex: 'type',
  },
  {
    title: t('routes.admin.bookManagement_publishDate'),
    dataIndex: 'publishDate',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD');
    },
  },
  {
    title: t('routes.admin.bookManagement_price'),
    dataIndex: 'price',
  },
  {
    title: t('common.status'),
    dataIndex: 'isActive',
    slots: { customRender: 'isActive' },
  },
  {
    title: t('routes.admin.bookManagement_createTime'),
    dataIndex: 'creationTime',
    customRender: ({ text }) => {
      return moment(text).format('YYYY-MM-DD HH:mm:ss');
    },
  },
];

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('routes.admin.bookManagement_name'),
    component: 'Input',
    colProps: { span: 8 },
  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'name',
    component: 'Input',
    label: t('routes.admin.bookManagement_name'),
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
    field: 'type',
    component: 'Select',
    label: t('routes.admin.bookManagement_type'),
    labelWidth: 130,
    defaultValue: 'Undefined', //设置默认值
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      //设置选项值
      options: [
        {
          label: 'Undefined',
          value: 'Undefined',
          key: 0,
        },
        {
          label: 'Adventure',
          value: 'Adventure',
          key: 1,
        },
      ],
      //disabled: true,
    },
  },
  {
    field: 'publishDate',
    component: 'DatePicker',
    label: t('routes.admin.bookManagement_publishDate'),
    defaultValue: new Date(), //设置默认值
    required: true,
    labelWidth: 85,
    colProps: {
      span: 12,
    },
  },
  {
    field: 'price',
    component: 'InputNumber',
    label: t('routes.admin.bookManagement_price'),
    required: true,
    defaultValue: 0, //设置默认值
    labelWidth: 130,
    colProps: {
      span: 12,
    },
  },
];

export const editFormSchema: FormSchema[] = [
  {
    field: 'name',
    component: 'Input',
    label: t('routes.admin.bookManagement_name'),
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
    field: 'type',
    component: 'Select',
    label: t('routes.admin.bookManagement_type'),
    labelWidth: 130,
    defaultValue: 'Undefined', //设置默认值
    required: true,
    colProps: {
      span: 12,
    },
    componentProps: {
      //设置选项值
      options: [
        {
          label: 'Undefined',
          value: 'Undefined',
          key: 0,
        },
        {
          label: 'Adventure',
          value: 'Adventure',
          key: 1,
        },
      ],
      //disabled: true,
    },
  },
  {
    field: 'publishDate',
    component: 'DatePicker',
    label: t('routes.admin.bookManagement_publishDate'),
    defaultValue: new Date(), //设置默认值
    required: true,
    labelWidth: 85,
    colProps: {
      span: 12,
    },
  },
  {
    field: 'price',
    component: 'InputNumber',
    label: t('routes.admin.bookManagement_price'),
    required: true,
    defaultValue: 0, //设置默认值
    labelWidth: 130,
    colProps: {
      span: 12,
    },
  },
];

/**
 * 分页列表
 * @param params
 * @returns
 */
export async function getTableListAsync(
  params: PagingBookListInput
): Promise<BookDtoPagedResultDto> {
  const _booksServiceProxy = new BooksServiceProxy();
  return _booksServiceProxy.page(params);
}

/**
 * 获取所有角色
 * @returns
 */
export async function getAllRoleAsync(): Promise<IdentityRoleDtoListResultDto> {
  const _roleServiceProxy = new RolesServiceProxy();
  return _roleServiceProxy.all();
}

/**
 * 创建书籍
 * @param param0
 */
export async function createBookAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();
  const _booksServiceProxy = new BooksServiceProxy();
  await _booksServiceProxy.create(request);
  changeOkLoading(false);
  message.success(t('common.operationSuccess'));
  resetFields();
  closeModal();
}

/**
 * 删除用户
 * @param param0
 */
export async function deleteBookAsync({ id, reload }) {
  try {
    const _booksServiceProxy = new BooksServiceProxy();
    openFullLoading();
    const request = new IdInput();
    request.id = id;
    await _booksServiceProxy.delete(request);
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
export async function updateBookAsync({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _booksServiceProxy = new BooksServiceProxy();
  await _booksServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
