<template>
  <div>

    <BasicTable @register="registerTable" size="small">

      <template #tableTitle> 空箱数量:{{ EmptyCount }} </template>

      <template #toolbar>
        <a-button preIcon="ant-design:plus-circle-outlined" type="primary" @click="EmptyIncell"
          v-auth="'WarehouseManagement.GoodsManagement.Create'">
          {{ t('空箱入库') }}
        </a-button>
      </template>

      <!-- <template #isActive="{ record }">
        <Tag :color="record.isActive ? 'green' : 'red'">
          {{ record.isActive ? t('common.enabled') : t('common.disEnabled') }}
        </Tag>
      </template> -->

      <template #action="{ record }">
        <TableAction
          :actions="[
            {
              icon: 'ant-design:edit-outlined',
              auth: 'WarehouseManagement.GoodsManagement.Update',
              label: t('叫料'),
              disabled: !canJzmCallMaterial(record),
              onClick: handleEdit.bind(null, record),
            },
          ]"
          :dropDownActions="[
            {
              event: 'clearInventory',
              label: t('库存清除'),
              auth: 'WarehouseManagement.StorageBoxManagement.Delete',
              onClick: () => handleOpenClearInventory(record),
            },
          ]"
        />
      </template>

    </BasicTable>


    <EmptyBoxIn @register="registerCreateGoodsModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <JzmCallGood @register="registerEditGoodsModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <BlindBox @register="registerBlindBoxModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <ImportGoodss @register="registerImportGoodssModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <JzmClearInventory @register="registerClearInventoryModal" @reload="reload" />
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue';
import { useMessage } from '/@/hooks/web/useMessage';
import { BasicTable, useTable, TableAction } from '/@/components/Table';
import {
  tableColumns,
  tableColumns2,
  searchFormSchema,
  getTableListAsync,
  getTableListAsync2,
  getTableListAsync3,
  getTableListAsync4,
  searchFormSchema2,
  canJzmCallMaterial,
} from './Jzm';
import { useModal } from '/@/components/Modal';
import EmptyBoxIn from './JzmEmptyBoxIn.vue';
import JzmCallGood from './JzmCallGood.vue';
import BlindBox from './BlindBox.vue';
import ImportGoodss from './ExcelImport.vue';
import JzmClearInventory from './JzmClearInventory.vue';
import { message } from 'ant-design-vue';
import {
  PagingStorageBoxListInput,
} from '/@/services/ServiceProxies';
import { useI18n } from '/@/hooks/web/useI18n';
import { Tag } from 'ant-design-vue';
import { router } from '/@/router';
export default defineComponent({
  name: 'Jzm',
  components: {
    BasicTable,
    TableAction,
    EmptyBoxIn,
    JzmCallGood,
    BlindBox,
    Tag,
    ImportGoodss,
    JzmClearInventory,
  },
  setup() {
    useMessage();
    var EmptyCount = ref<number>(0);
    let QRcode = ref<string>('')
    let MaterialProperty1 = ref<string>('')
    let MaterialProperty2 = ref<string>('')
    let MaterialCode = ref<string>('')
    const { t } = useI18n();
    const [registerCreateGoodsModal, { openModal: openCreateGoodsModal }] = useModal();

    const [registerEditGoodsModal, { openModal: openEditGoodsModal }] = useModal();

    const [registerBlindBoxModal, { openModal: openBlindBoxModal }] = useModal();

    const [registerImportGoodssModal, { openModal: openImportGoodssModal }] = useModal();

    const [registerClearInventoryModal, { openModal: openClearInventoryModal }] = useModal();

    async function getEmpty() {
      let params = new PagingStorageBoxListInput()
      await getTableListAsync2(params).then((result) => {
        if (result.items?.length == 0 || result.items == null) {
          EmptyCount.value = 0
        } else {
          console.log(result.totalCount)
          EmptyCount.value = result.totalCount;
        }

      })
    };

    (getEmpty())
    // table配置
    const [registerTable, { reload }] = useTable({
      columns: tableColumns2,
      formConfig: {
        labelWidth: 68,
        compact: true,
        showAdvancedButton: false,
        actionColOptions: {
          span: 6,
          style: { textAlign: 'right' as const },
        },
        schemas: searchFormSchema2,
      },
      api: getTableListAsync4,
      showTableSetting: true,
      useSearchForm: true,
      bordered: true,
      canResize: true,
      showIndexColumn: true,
      actionColumn: {
        width: 200,
        title: t('common.action'),
        dataIndex: 'action',
        slots: {
          customRender: 'action',
        },
        fixed: 'right',
      },
    });

    // 编辑用户
    const handleEdit = (record: Recordable) => {
      openEditGoodsModal(true, {
        record: record,
      });
    };

    const handleOpenClearInventory = (record: Recordable) => {
      openClearInventoryModal(true, { record });
    };

    // 绑定容器
    const handleBlindBox = (record: Recordable) => {
      openBlindBoxModal(true, {
        record: record,
      });
    };
    const EmptyIncell = async () => {
      await router.replace('/EmptyIncellPC');
    };
    async function scanQRCode() {
      if (QRcode.value.length != 21 && QRcode.value.length != 25) {
        message.error("二维码违规无法正常识别")
        return
      }

      MaterialProperty1.value = QRcode.value.slice(0, 6);
      MaterialProperty2.value = QRcode.value.slice(6, 10);
      MaterialCode.value = QRcode.value.slice(12, 21);
      reload();
    }

    return {
      QRcode,
      MaterialProperty1,
      MaterialProperty2,
      MaterialCode,
      scanQRCode,
      EmptyCount,
      EmptyIncell,
      registerTable,
      handleEdit,
      registerCreateGoodsModal,
      openCreateGoodsModal,
      registerEditGoodsModal,
      registerBlindBoxModal,
      registerImportGoodssModal,
      openImportGoodssModal,
      registerClearInventoryModal,
      handleOpenClearInventory,
      handleBlindBox,
      canJzmCallMaterial,
      t,
      reload,
    };
  },
});
</script>