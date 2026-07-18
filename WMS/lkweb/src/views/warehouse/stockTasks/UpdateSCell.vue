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
    <BasicForm @register="registerUpdateSCellForm" />
  </BasicModal>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm } from '/@/components/Form/index';
  import { editSCellFormSchema, getAllCellAsync, SetStartCellAsync } from './StockTask';
  import { UpdateStockTaskCellDto, StockTaskDto } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  export default defineComponent({
    name: 'UpdateSCell',
    components: {
      BasicModal,
      BasicForm,
    },
    emits: ['reload', 'clearSelectedRowKeys'],
    setup(_, { emit }) {
      const [
        registerUpdateSCellForm,
        { getFieldsValue, validate, setFieldsValue, resetFields, updateSchema },
      ] = useForm({
        labelWidth: 120,
        schemas: editSCellFormSchema,
        showActionButtonGroup: false,
      });
      const { t } = useI18n();
      let currentStockTaskInfo = new StockTaskDto();
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        console.log(data.record);
        console.log('*****');
        currentStockTaskInfo = data.record;
        setFieldsValue({
          stockBarcode: data.record.stockBarcode,
        });
      });
      class CellItrem {
        label: string | undefined;
        value: string | undefined;
      }
      const visibleChange = async (visible: boolean) => {
        if (visible) {
          await getAllCellAsync()
            .then((response) => {
              console.log(response);
              let itemCells: CellItrem[] = [];
              response.items?.forEach((e) => {
                let cellitem = new CellItrem();
                cellitem.label = e.cellCode;
                cellitem.value = e.id;
                itemCells.push(cellitem);
              });

              console.log(itemCells);
              (editSCellFormSchema[1].componentProps as any).options = itemCells;
              updateSchema(editSCellFormSchema); //更新架构数据
            })
            .catch(() => {
              // message.error(t('common.operationFail'));
            });
        } else {
          resetFields();
          // (editSCellFormSchema[1].componentProps as any).options = [];
        }
      };

      const submit = async () => {
        try {
          let request = getFieldsValue() as UpdateStockTaskCellDto;
          // let updateStockTaskInput = new UpdateStockTaskInput();
          request.id = currentStockTaskInfo.id;
          console.log(request);
          await SetStartCellAsync({
            request: request,
            changeOkLoading,
            validate,
            closeModal,
            resetFields,
          });
          emit('clearSelectedRowKeys');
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
        registerUpdateSCellForm,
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
