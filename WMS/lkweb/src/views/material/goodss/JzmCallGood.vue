<template>
  <BasicModal :title="t('创建出库任务')" :width="600" :canFullscreen="false" @ok="submit" @cancel="cancel"
    @register="registerModal" @visible-change="visibleChange" :destroyOnClose="true" :maskClosable="false">
    <BasicForm @register="registerGoodsForm" />
  </BasicModal>
</template>

<script lang="ts">
import { defineComponent } from 'vue';
import { BasicModal, useModalInner } from '/@/components/Modal';
import { BasicForm, useForm } from '/@/components/Form/index';
import { editFormSchema, createCTUOutlgp } from './Jzm';
import { GoodsOutDto, StorageBoxDetailDto, InstrumentType } from '/@/services/ServiceProxies';
import { useI18n } from '/@/hooks/web/useI18n';
import { message } from 'ant-design-vue';
import {createGoodsOut,createGoodsOut2} from '/@/views/mobile/business/outCell';
export default defineComponent({
  name: 'JzmCallGood',
  components: {
    BasicModal,
    BasicForm,
  },
  emits: ['reload'],
  setup(_, { emit }) {
    const [registerGoodsForm, { getFieldsValue, validate, setFieldsValue, resetFields }] =
      useForm({
        labelWidth: 120,
        schemas: editFormSchema,
        showActionButtonGroup: false,
      });
    const { t } = useI18n();
    let currentGoodsInfo = new StorageBoxDetailDto();

    const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
      currentGoodsInfo = data.record;
      let outWarehouse = "";

      switch (data.record.processStatusCode) {
        case "来料":
          outWarehouse = "来料库";
          break;
        case "热处理":
          outWarehouse = "热处理完工库";
          break;
        case "基准面":
          outWarehouse = "基准面完工库";
          break;
        default:
          outWarehouse = "";
      }

      setFieldsValue({
        goodsCode: data.record.goodsCode,
        goodsName: data.record.goodsName,
        goodsProperty1: data.record.goodsProperty1,
        goodsProperty2: data.record.goodsProperty2,
        goodsNumber: data.record.goodsNumber,
        processStatusCode: data.record.processStatusCode,
        materialStatusCode: data.record.materialStatusCode,
        outWarehouse: outWarehouse,
        inWarehouse: "",
        endCode: "",
        boxCode : data.record.boxCode,
        quantity:data.record.quantity
      });
    });

    const visibleChange = async (visible: boolean) => {
      if (visible) {
      } else {
      }
    };

    const submit = async () => {
      try {
        let request = getFieldsValue() as GoodsOutDto;
        request.goodsId = currentGoodsInfo.goodsId;
        console.log(request)
        if (request.endCode == '') {
          message.error('出库库位为空')
          return;
        }
        // await createCTUOutlgp({
        //   request: request,
        //   changeOkLoading,
        //   validate,
        //   closeModal,
        //   resetFields,
        // });

        
        await createGoodsOut2(request);
        closeModal();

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
      registerGoodsForm,
      submit,
      visibleChange,
      cancel,
      t,
    };
  },
});
</script>
<style lang="less" scoped>
.ant-checkbox-wrapper+.ant-checkbox-wrapper {
  margin-left: 0px;
}
</style>