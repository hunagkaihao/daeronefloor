<template>
  <BasicModal
    :title="t('编辑')"
    :width="600"
    :canFullscreen="false"
    @ok="submit"
    @cancel="cancel"
    @register="registerModal"
    @visible-change="visibleChange"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <BasicForm @register="registerTestSiteForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { editFormSchema, updateTestSiteAsync } from './TestSite';
  import { UpdateTestSiteDto, TestSiteDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'EditTestSite',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const [registerTestSiteForm, { getFieldsValue, validate, setFieldsValue, resetFields }] = useForm(
        {
          labelWidth: 120,
          schemas: editFormSchema,
          showActionButtonGroup: false,
        }
      );
      const { t } = useI18n();
      let currentTestSiteInfo = new TestSiteDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentTestSiteInfo = data.record;
        setFieldsValue({
          testDepartment: data.record.testDepartment,
          testSiteName: data.record.testSiteName,
          testSitePosition: data.record.testSitePosition,
          stationCode: data.record.stationCode,
        });
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as UpdateTestSiteDto;
          // let updateTestSiteInput = new UpdateTestSiteInput();
          request.id = currentTestSiteInfo.id;
          // request.publishDate = request.publishDate.format();
          await updateTestSiteAsync({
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
        registerTestSiteForm,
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
