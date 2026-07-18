<template>
  <BasicModal
    :title="t('routes.warehouse.cellManagement_edit_cell')"
    :width="600"
    :canFullscreen="false"
    @ok="submit"
    @cancel="cancel"
    @register="registerModal"
    @visible-change="visibleChange"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <BasicForm @register="registerAgvTaskForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { editFormSchema, updateAgvTaskAsync } from './AgvTask';
  import { UpdateAgvTaskDto, AgvTaskDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'EditAgvTask',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const [registerAgvTaskForm, { getFieldsValue, validate, setFieldsValue, resetFields }] =
        useForm({
          labelWidth: 120,
          schemas: editFormSchema,
          showActionButtonGroup: false,
        });
      const { t } = useI18n();
      let currentAgvTaskInfo = new AgvTaskDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentAgvTaskInfo = data.record;
        setFieldsValue({
          reqCode: data.record.reqCode,
          clientCode: data.record.clientCode,
          podCode: data.record.podCode,
        });
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as UpdateAgvTaskDto;
          // let updateAgvTaskInput = new UpdateAgvTaskInput();
          request.id = currentAgvTaskInfo.id;
          // request.publishDate = request.publishDate.format();
          await updateAgvTaskAsync({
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
        registerAgvTaskForm,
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
