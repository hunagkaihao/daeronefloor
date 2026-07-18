<template>
  <BasicModal
    :width="520"
    :title="t('容器解绑确认')"
    :canFullscreen="false"
    @ok="submit"
    @cancel="cancel"
    @register="registerModal"
    @visible-change="visibleChange"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <BasicForm @register="registerForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { unbindCellFormSchema, unbindStorageBoxCellAsync } from './StorageBox';
  import { useI18n } from '/@/hooks/web/useI18n';

  export default defineComponent({
    name: 'UnbindStorageBoxCell',
    components: { BasicModal, BasicForm },
    emits: ['reload'],
    setup(_, { emit }) {
      const { t } = useI18n();
      let storageBoxBarcode = '';
      const [registerForm, { getFieldsValue, setFieldsValue, resetFields }] = useForm({
        labelWidth: 100,
        schemas: unbindCellFormSchema,
        showActionButtonGroup: false,
      });
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        storageBoxBarcode = data?.storageBoxBarcode ?? '';
        const cell = data?.cellCode;
        setFieldsValue({
          cellCode: cell !== undefined && cell !== null && String(cell).trim() !== '' ? cell : '-',
          ctnrTyp: '1',
        });
      });

      const visibleChange = (visible: boolean) => {
        if (!visible) {
          resetFields();
        }
      };

      const submit = async () => {
        try {
          const { ctnrTyp } = getFieldsValue() as { ctnrTyp: string };
          const ok = await unbindStorageBoxCellAsync({
            storageBoxBarcode,
            ctnrTyp: ctnrTyp ?? '1',
            changeOkLoading,
            closeModal,
            resetFields,
          });
          if (ok) {
            emit('reload');
          }
        } catch {
          changeOkLoading(false);
        }
      };

      const cancel = () => {
        resetFields();
        closeModal();
      };

      return {
        t,
        registerModal,
        registerForm,
        submit,
        cancel,
        visibleChange,
      };
    },
  });
</script>
