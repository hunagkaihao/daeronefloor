<template>
    <div>
      <BasicTable @register="registerTable" size="small">
        <template #tableTitle>
          空箱数量:{{EmptyCount}}
        </template>
        <template #toolbar>
          <!-- <h1>空箱数量{{}}</h1> -->
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="putShelfStockIn"
            v-auth="'WarehouseManagement.GoodsManagement.Create'"
          >
            {{ t('组盘入库') }}
          </a-button>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="EmptyoutCell"
            v-auth="'WarehouseManagement.GoodsManagement.Create'"
          >
            {{ t('补充空箱') }}
          </a-button>
        </template>
        <template #isActive="{ record }">
          <Tag :color="record.isActive ? 'green' : 'red'">
            {{ record.isActive ? t('common.enabled') : t('common.disEnabled') }}
          </Tag>
        </template>
      </BasicTable>
      <CreateGoods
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
    import CreateGoods from './CreateGoods.vue';
    import JzmCallGood from './JzmCallGood.vue';
    import BlindBox from './BlindBox.vue';
    import ImportGoodss from './ExcelImport.vue';
    import { useI18n } from '/@/hooks/web/useI18n';
    import { Tag } from 'ant-design-vue';
    import { router } from '/@/router';
    import {
      PagingStorageBoxListInput
    } from '/@/services/ServiceProxies';
    export default defineComponent({
      name: 'Jzm',
      components: {
        BasicTable,
        TableAction,
        CreateGoods,
        JzmCallGood,
        BlindBox,
        Tag,
        ImportGoodss,
      },
      setup() {
        const { createConfirm } = useMessage();
        const { t } = useI18n();
        const [registerCreateGoodsModal, { openModal: openCreateGoodsModal }] = useModal();
  
        const [registerEditGoodsModal, { openModal: openEditGoodsModal }] = useModal();
  
        const [registerBlindBoxModal, { openModal: openBlindBoxModal }] = useModal();
  
        const [registerImportGoodssModal, { openModal: openImportGoodssModal }] = useModal();
        var EmptyCount = ref<number>(0);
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
        const EmptyoutCell = async () => {
            await router.replace('/EmptyoutCellPC');
        };

        const putShelfStockIn = async () => {
        await router.replace('/putShelfStockInPC');
      };

        return {
          EmptyCount,
          EmptyoutCell,
          putShelfStockIn,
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
  