<template>
  <BasicModal
    :title="t('库存清除')"
    :width="760"
    :canFullscreen="false"
    @ok="submit"
    @register="registerModal"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <a-alert
      type="warning"
      show-icon
      class="mb-3"
      :message="t('将清空该容器下全部组盘明细与绑定物料，容器本身保留。请确认后填写删除原因。')"
    />
    <a-descriptions bordered size="small" :column="2" class="mb-3">
      <a-descriptions-item :label="t('容器编号')">{{ display.boxCode || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('货位')">{{ display.cellCode || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('料号')">{{ display.goodsCode || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('品名')">{{ display.goodsName || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('批号')">{{ display.goodsProperty1 || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('供应商')">{{ display.goodsProperty2 || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('数量')">{{ display.number ?? '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('质量(公斤)')">{{ display.quantity ?? '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('工序状态')">{{ display.processStatusCode || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('物料状态')">{{ display.materialStatusCode || '—' }}</a-descriptions-item>
      <a-descriptions-item :label="t('时间')" :span="2">{{ display.createTimeText }}</a-descriptions-item>
    </a-descriptions>
    <BasicForm @register="registerForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent, reactive } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { FormSchema } from '/@/components/Table';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { message } from 'ant-design-vue';
  import { Alert, Descriptions } from 'ant-design-vue';
  import { deleteInventoryByBoxCodeAsync } from './Jzm';

  type RowRecord = Record<string, any>;

  function formatCreateTime(v: any): string {
    if (v == null || v === '') return '—';
    if (typeof v?.format === 'function') {
      return v.format('YYYY-MM-DD HH:mm:ss');
    }
    return String(v);
  }

  export default defineComponent({
    name: 'JzmClearInventory',
    components: {
      BasicModal,
      BasicForm,
      AAlert: Alert,
      ADescriptions: Descriptions,
      ADescriptionsItem: Descriptions.Item,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const { t } = useI18n();
      const display = reactive({
        boxCode: '',
        cellCode: '',
        goodsCode: '',
        goodsName: '',
        goodsProperty1: '',
        goodsProperty2: '',
        number: undefined as number | undefined,
        quantity: undefined as number | undefined,
        processStatusCode: '',
        materialStatusCode: '',
        createTimeText: '—',
      });

      const schemas: FormSchema[] = [
        {
          field: 'deleteReason',
          label: t('删除原因'),
          component: 'InputTextArea',
          required: true,
          colProps: { span: 24 },
          componentProps: {
            rows: 4,
            maxlength: 500,
            showCount: true,
            placeholder: t('请填写删除原因'),
          },
        },
      ];

      const [registerForm, { validate, resetFields, getFieldsValue }] = useForm({
        labelWidth: 88,
        schemas,
        showActionButtonGroup: false,
      });

      let boxBarcode = '';

      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data: { record: RowRecord }) => {
        resetFields();
        const r = data?.record ?? {};
        boxBarcode = r.boxCode ?? '';
        display.boxCode = r.boxCode ?? '';
        display.cellCode = r.cellCode ?? '';
        display.goodsCode = r.goodsCode ?? '';
        display.goodsName = r.goodsName ?? '';
        display.goodsProperty1 = r.goodsProperty1 ?? '';
        display.goodsProperty2 = r.goodsProperty2 ?? '';
        display.number = r.number;
        display.quantity = r.quantity;
        display.processStatusCode = r.processStatusCode ?? '';
        display.materialStatusCode = r.materialStatusCode ?? '';
        display.createTimeText = formatCreateTime(r.createTime);
      });

      const submit = async () => {
        if (!boxBarcode?.trim()) {
          message.error(t('容器编号为空，无法清除'));
          return;
        }
        try {
          await validate();
          const { deleteReason } = getFieldsValue() as { deleteReason?: string };
          const reason = (deleteReason ?? '').trim();
          if (!reason) {
            message.error(t('请填写删除原因'));
            return;
          }
          changeOkLoading(true);
          await deleteInventoryByBoxCodeAsync(boxBarcode.trim(), reason);
          changeOkLoading(false);
          message.success(t('common.operationSuccess'));
          closeModal();
          emit('reload');
        } catch {
          changeOkLoading(false);
        }
      };

      return { t, registerModal, registerForm, display, submit };
    },
  });
</script>
