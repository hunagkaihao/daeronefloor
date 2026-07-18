<template>
  <BasicModal
    :width="600"
    :title="t('routes.admin.bookManagement_create_book')"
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
  import { defineComponent, ref } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { createFormSchema, createBookAsync } from './Book';
  import { CreateBookDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'CreateBook',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload'],
    setup(_, { emit }) {
      // 加载父组件方法
      // defineEmits(['reload']);
      // const ctx = useContexts();

      const { t } = useI18n();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner();
      const [registerBookForm, { getFieldsValue, validate, resetFields }] = useForm({
        labelWidth: 120,
        schemas: createFormSchema,
        showActionButtonGroup: false,
      });

      const visibleChange = async (visible: boolean) => {
        if (visible) {
        } else {
          resetFields();
        }
      };

      // // 选择角色
      // const onRoleSelectedChange = (value: string[]) => {
      //   ;
      //   // defaultRolesRef.defaultRoles.splice(0, defaultRolesRef.defaultRoles.length);
      //   value.forEach((e) => {
      //     defaultRolesRef.defaultRoles.push(e);
      //   });
      // };

      // 保存用户
      const submit = async () => {
        try {
          let request = getFieldsValue() as CreateBookDto;
          // console.log(11);
          request.publishDate = moment(request.publishDate).format();
          // request.roleNames = defaultRolesRef.value;
          // console.log(request);
          // console.log(request.publishDate);
          await createBookAsync({
            request,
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
        t,
        cancel,
        registerModal,
        registerBookForm,
        submit,
        visibleChange,
      };
    },
  });
</script>
<style lang="less" scoped>
  .ant-checkbox-wrapper + .ant-checkbox-wrapper {
    margin-left: 0px;
  }
</style>
