<template>
  <BasicModal
    :title="t('routes.warehouse.shelfManagement_blindBox')"
    :width="600"
    :canFullscreen="false"
    @ok="submit"
    @cancel="cancel"
    @register="registerModal"
    @visible-change="visibleChange"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <BasicForm @register="registerShelfForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { blindBoxFormSchema, blindBoxAsync } from './Shelf';
  import { CreateShelfDetailInput, ShelfDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'BlindBox',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const [registerShelfForm, { getFieldsValue, validate, setFieldsValue, resetFields }] =
        useForm({
          labelWidth: 120,
          schemas: blindBoxFormSchema,
          showActionButtonGroup: false,
        });
      const { t } = useI18n();
      let currentShelfInfo = new ShelfDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentShelfInfo = data.record;
        setFieldsValue({
          storageBoxBarCode: '',
          // quantity: '1',
        });
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as CreateShelfDetailInput;
          // let updateShelfInput = new UpdateShelfInput();
          request.shelfId = currentShelfInfo.id;
          request.stotageBoxId = 0;
          // request.publishDate = request.publishDate.format();
          await blindBoxAsync({
            request: request,
            changeOkLoading,
            validate,
            closeModal,
            resetFields,
          });
          emit('reload');
        } catch (error) {
          changeOkLoading(false);
        }
      };
      const cancel = () => {
        resetFields();
        closeModal();
      };

      return {
        registerModal,
        registerShelfForm,
        submit,
        visibleChange,
        cancel,
        t,
      };
    },
  });
</script>
<style lang="less" scoped>
  .ant-checkbox-wrapper + .ant-checkbox-wrapper {
    margin-left: 0px;
  }
</style>
