<template>
  <BasicModal
    :width="520"
    :title="t('容器绑定')"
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
  import { bindCellFormSchema, bindStorageBoxCellAsync } from './StorageBox';
  import { useI18n } from '/@/hooks/web/useI18n';

  export default defineComponent({
    name: 'BindStorageBoxCell',
    components: { BasicModal, BasicForm },
    emits: ['reload'],
    setup(_, { emit }) {
      const { t } = useI18n();
      const [registerForm, { getFieldsValue, validate, setFieldsValue, resetFields }] = useForm({
        labelWidth: 100,
        schemas: bindCellFormSchema,
        showActionButtonGroup: false,
      });
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        setFieldsValue({
          storageBoxBarcode: data?.storageBoxBarcode ?? '',
          newCellName: '',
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
          const request = getFieldsValue() as {
            storageBoxBarcode: string;
            newCellName: string;
            ctnrTyp: string;
          };
          const ok = await bindStorageBoxCellAsync({
            request,
            changeOkLoading,
            validate,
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
