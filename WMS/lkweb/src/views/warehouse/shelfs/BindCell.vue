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
  import { blindCellFormSchema, bindCellAsync } from './Shelf';
  import { ShelfBindCellDto, ShelfDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'BindCell',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const [registerShelfForm, { getFieldsValue, validate, setFieldsValue, resetFields }] =
        useForm({
          labelWidth: 120,
          schemas: blindCellFormSchema,
          showActionButtonGroup: false,
        });
      const { t } = useI18n();
      let currentShelfInfo = new ShelfDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentShelfInfo = data.record;
        setFieldsValue({
          shelfCode: data.record.shelfCode,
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
          let request = getFieldsValue() as ShelfBindCellDto;
          // let updateShelfInput = new UpdateShelfInput();
          request.shelfId = currentShelfInfo.id;
          request.shelfCode = currentShelfInfo.shelfCode;
          // request.publishDate = request.publishDate.format();
          await bindCellAsync({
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
