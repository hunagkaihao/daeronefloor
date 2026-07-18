<template>
  <BasicModal
    :title="t('routes.admin.bookManagement_edit_book')"
    :width="600"
    :canFullscreen="false"
    @ok="submit"
    @cancel="cancel"
    @register="registerModal"
    @visible-change="visibleChange"
    :bodyStyle="{ 'padding-top': '0' }"
    :destroyOnClose="true"
    :maskClosable="false"
  >
    <BasicForm @register="registerBookForm" />
  </BasicModal>
</template>

<script lang="ts">
  import moment from 'moment'; //leixd
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { editFormSchema, updateBookAsync } from './Book';
  import { UpdateBookDto, BookDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'EditBook',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      const [registerBookForm, { getFieldsValue, validate, setFieldsValue, resetFields }] = useForm(
        {
          labelWidth: 120,
          schemas: editFormSchema,
          showActionButtonGroup: false,
        }
      );
      const { t } = useI18n();
      let currentBookInfo = new BookDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        currentBookInfo = data.record;
        setFieldsValue({
          name: data.record.name,
          type: data.record.type,
          publishDate: data.record.publishDate,
          price: data.record.price,
        });
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as UpdateBookDto;
          // let updateBookInput = new UpdateBookInput();
          request.id = currentBookInfo.id;
          request.publishDate = moment(request.publishDate).format();
          // request.publishDate = request.publishDate.format();
          await updateBookAsync({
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
        registerBookForm,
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
