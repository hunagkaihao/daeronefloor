<template>
    <div>
      <BasicTable @register="registerTable" size="small">
        <!-- <template #form-qrCode>
          <a-input
            v-model:value="QRcode"
            placeholder="输入/扫描物料二维码"
            allowClear
            @keyup.enter="scanQRCode"
          >
            <template #prefix>
              <scan-outlined />
            </template> 
            </a-input
        ></template>
        <template #form-code>
          <a-input
            v-model:value="MaterialCode"
            placeholder="请输入"
            allowClear
          >
            </a-input
        ></template>
        <template #form-property1 field="goodsProperty1">
          <a-input
            v-model:value="MaterialProperty1"
            placeholder="请输入"
            allowClear
            field="goodsProperty1"
          >
            </a-input
        ></template>
        <template #form-property2>
          <a-input
            v-model:value="MaterialProperty2"
            placeholder="请输入"
            allowClear
          >
            </a-input
        ></template> -->
        <template #tableTitle>
          空箱数量:{{EmptyCount}}
        </template>
        <template #toolbar>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="EmptyIncell"
            v-auth="'WarehouseManagement.GoodsManagement.Create'"
          >
            {{ t('空箱入库') }}
          </a-button>
          <!-- <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="openImportGoodssModal"
            v-auth="'WarehouseManagement.GoodsManagement.Create'"
          >
            {{ t('EXCEL导入') }}
          </a-button> -->
        </template>
        <template #isActive="{ record }">
          <Tag :color="record.isActive ? 'green' : 'red'">
            {{ record.isActive ? t('common.enabled') : t('common.disEnabled') }}
          </Tag>
        </template>
        <template #action="{ record }">
          <TableAction
            :actions="[
              {
                icon: 'ant-design:edit-outlined',
                auth: 'WarehouseManagement.GoodsManagement.Update',
                label: t('叫料'),
                onClick: handleEdit.bind(null, record),
              },
            ]"
            
          />
        </template>
      </BasicTable>
      <EmptyBoxIn
        @register="registerCreateGoodsModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
      <JzmCallGood
        @register="registerEditGoodsModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
      <BlindBox
        @register="registerBlindBoxModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
      <ImportGoodss
        @register="registerImportGoodssModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
    </div>
  </template>
  
  <script lang="ts">
    import { defineComponent,ref } from 'vue';
    import { useMessage } from '/@/hooks/web/useMessage';
    import { BasicTable, useTable, TableAction } from '/@/components/Table';
    import { tableColumns, searchFormSchema, getTableListAsync,getTableListAsync2 } from './Jzm';
    import { useModal } from '/@/components/Modal';
    import EmptyBoxIn from './JzmEmptyBoxIn.vue';
    import JzmCallGood from './JzmCallGood.vue';
    import BlindBox from './BlindBox.vue';
    import ImportGoodss from './ExcelImport.vue';
    import { message } from 'ant-design-vue';
    import {
      PagingStorageBoxListInput,PageStorageBoxDetailByOrderandGoods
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
      },
      setup() {
        const { createConfirm } = useMessage();
        var EmptyCount = ref<number>(0);
        let QRcode = ref<string>('')
        let MaterialProperty1 = ref<string>('')
        let  MaterialProperty2 = ref<string>('')
        let  MaterialCode = ref<string>('')
        const { t } = useI18n();
        const [registerCreateGoodsModal, { openModal: openCreateGoodsModal }] = useModal();
  
        const [registerEditGoodsModal, { openModal: openEditGoodsModal }] = useModal();
  
        const [registerBlindBoxModal, { openModal: openBlindBoxModal }] = useModal();
  
        const [registerImportGoodssModal, { openModal: openImportGoodssModal }] = useModal();
        async function getEmpty(){
          let params = new PagingStorageBoxListInput()
          await getTableListAsync2(params).then((result)=>{
                if(result.items?.length == 0 || result.items == null){
                    EmptyCount.value = 0
                }else{
                    console.log(result.totalCount)
                    EmptyCount.value = result.totalCount
                }
                
         })
        };
        (getEmpty())
        // table配置
        const [registerTable, { reload }] = useTable({
          columns: tableColumns,
          formConfig: {
            labelWidth: 70,
            schemas: searchFormSchema,
            
          },
          api: getTableListAsync,
          showTableSetting: true,
          useSearchForm: true,
          bordered: true,
          canResize: true,
          showIndexColumn: true,
          actionColumn: {
            width: 150,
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
        if(QRcode.value.length != 21 && QRcode.value.length != 25){
          message.error("二维码违规无法正常识别")
          return
        }
        
        MaterialProperty1.value = QRcode.value.slice(0,6);
        MaterialProperty2.value = QRcode.value.slice(6,10);
        MaterialCode.value =QRcode.value.slice(12,21);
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
          handleBlindBox,
          t,
          reload,
        };
      },
    });
  </script>
  