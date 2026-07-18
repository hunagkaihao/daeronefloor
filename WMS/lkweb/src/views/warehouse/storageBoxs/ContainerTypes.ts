import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
    ContainerTypesServiceProxy,
    PagingContainerTypeListInput,
    ContainerTypeDtoPagedResultDto,
    ContainerTypeDto,
    CreateContainerTypeDto,
    IdIntInput,
    UpdateContainerTypeDto,
} from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
import { useLoading } from '/@/components/Loading';
import { useI18n } from '/@/hooks/web/useI18n';
const { t } = useI18n();
export const tableColumns: BasicColumn[] = [
    {
      title: t('容器类型'),
      dataIndex: 'ctnrCode',
    },
    {
      title: t('容器名称'),
      dataIndex: 'ctnrName',
    },
    {
      title: t('长'),
      dataIndex: 'length',
    },
    {
      title: t('宽'),
      dataIndex: 'width',
    },
    {
      title: t('高'),
      dataIndex: 'depth',
    },

  ];

  export const createFormSchema: FormSchema[] = [
    {
      field: 'ctnrCode',
      component: 'Input',
      label: t('容器类型'),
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
      field: 'ctnrName',
      component: 'Input',
      label: t('容器名称'),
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
      field: 'length',
      component: 'Input',
      label: t('容器长度'),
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
      field: 'width',
      component: 'Input',
      label: t('容器宽度'),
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
      field: 'depth',
      component: 'Input',
      label: t('容器深度'),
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
      field: 'ctnrCode',
      component: 'Input',
      label: t('容器类型'),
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
      field: 'ctnrName',
      component: 'Input',
      label: t('容器名称'),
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
      field: 'length',
      component: 'Input',
      label: t('容器长度'),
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
      field: 'width',
      component: 'Input',
      label: t('容器宽度'),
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
      field: 'depth',
      component: 'Input',
      label: t('容器深度'),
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
    params: PagingContainerTypeListInput
  ): Promise<ContainerTypeDtoPagedResultDto> {
    const _storageBoxsServiceProxy = new ContainerTypesServiceProxy();
    return _storageBoxsServiceProxy.page(params);
  }

  export async function create({
    request,
    changeOkLoading,
    validate,
    closeModal,
    resetFields,
  }) {
    changeOkLoading(true);
    await validate();
    const _goodssServiceProxy = new ContainerTypesServiceProxy();
    await _goodssServiceProxy.create(request);
    changeOkLoading(false);
    message.success(t('common.operationSuccess'));
    resetFields();
    closeModal();
  }


export async function del({ id, reload }) {
  try {
    const _storageBoxsServiceProxy = new ContainerTypesServiceProxy();

    const request = new IdIntInput();
    request.id = id;
    await _storageBoxsServiceProxy.delete(request);

    message.success(t('common.operationSuccess'));
    reload();
  } catch (error) {

  }
}


/**
 * 编辑用户
 * @param param0
 */
export async function update({
  request,
  changeOkLoading,
  validate,
  closeModal,
  resetFields,
}) {
  changeOkLoading(true);
  await validate();

  const _storageBoxsServiceProxy = new ContainerTypesServiceProxy();
  await _storageBoxsServiceProxy.update(request);
  changeOkLoading(false);
  resetFields();
  message.success(t('common.operationSuccess'));
  closeModal();
}
