<template>
    <BasicModal
      :width="600"
      :title="t('编辑容器类型')"
      :canFullscreen="false"
      @ok="submit"
      @cancel="cancel"
      @register="registerModal"
      @visible-change="visibleChange"
      :destroyOnClose="true"
      :maskClosable="false"
    >
      <BasicForm @register="registerStorageBoxForm" />
    </BasicModal>
  </template>
  
  <script lang="ts">
    import { defineComponent } from 'vue';
    import { BasicModal, useModalInner } from '/@/components/Modal';
    import { BasicForm, useForm } from '/@/components/Form/index';
    import { update,editFormSchema } from './ContainerTypes';
    import { UpdateContainerTypeDto } from '/@/services/ServiceProxies';
    import { useI18n } from '/@/hooks/web/useI18n';
    export default defineComponent({
      name: 'EditContainerType',
      components: {
        BasicModal,
        BasicForm,
      },
      emits: ['reload'],
      setup(_, { emit }) {
      const [registerStorageBoxForm, { getFieldsValue, validate, setFieldsValue, resetFields }] =
        useForm({
          labelWidth: 120,
          schemas: editFormSchema,
          showActionButtonGroup: false,
        });
      const { t } = useI18n();
      let currentStorageBoxInfo = new UpdateContainerTypeDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentStorageBoxInfo = data.record;
        setFieldsValue({
          ctnrCode: data.record.ctnrCode,
          ctnrName: data.record.ctnrName,
          length: data.record.length,
          width:data.record.width,
          depth: data.record.depth,
        });
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as UpdateContainerTypeDto;
          // let updateStorageBoxInput = new UpdateStorageBoxInput();
          request.id = currentStorageBoxInfo.id;
          // request.publishDate = request.publishDate.format();
          await update({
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
        registerStorageBoxForm,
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
  