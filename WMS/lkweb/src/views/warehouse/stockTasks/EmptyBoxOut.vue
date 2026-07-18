<template>
  <div>
    <a-row>
      <BasicTable
        @register="registerTable"
        @selection-change="onSelectChange"
        :clickToRowSelect="false"
        size="small"
      >
        <template #toolbar>
          
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="handleTaskAssignOut"
            v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
          >
            {{ t('出库') }}
          </a-button>
        </template>
        <template #isActive="{ record }">
          <Tag :color="record.isActive ? 'green' : 'red'">
            {{ record.isActive ? t('common.enabled') : t('common.disEnabled') }}
          </Tag>
        </template>
      </BasicTable>
    </a-row>
    <CreateEmptyBoxOut
      @register="registerCreateEmptyBoxOutModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
  </div>
</template>

<script lang="ts">
  import { defineComponent, ref } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { BasicTable, useTable, TableAction } from '/@/components/Table';
  import {
    tableColumns,
    searchFormSchema,
    getTableListAsync,
    taskAssignOutAsync,
  } from './EmptyBoxOut';
  import { useModal } from '/@/components/Modal';
  import CreateEmptyBoxOut from './CreateEmptyBoxOut.vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'EmptyBoxOut',
    components: {
      BasicTable,
      CreateEmptyBoxOut,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerCreateEmptyBoxOutModal, { openModal: openCreateEmptyBoxOutModal }] =
        useModal();
      const selectedBoxIdRef = ref('');
      const selectedBoxCodeRef = ref('');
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
        showIndexColumn: false,
        rowSelection: { type: 'radio' },
        // actionColumn: {
        //   width: 140,
        //   title: t('common.action'),
        //   dataIndex: 'action',
        //   slots: {
        //     customRender: 'action',
        //   },
        //   fixed: 'right',
        // },
      });

      //勾选事件
      const onSelectChange = async ({ rows }) => {
        console.log(rows);
        if (rows.length > 0) {
          selectedBoxIdRef.value = rows[0].id;
          selectedBoxCodeRef.value = rows[0].storageBoxBarcode;
          // console.log(rows[0].id);
        } else {
          selectedBoxIdRef.value = '';
          selectedBoxCodeRef.value = '';
        }

        // rows[0] is undefined
        // selectedDataDictionaryIdRef.value = rows[0].id;
        // reload();
      };

      const handleTaskAssignOut = async () => {
        let msg = t('routes.stockTask.btn_taskAssign');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await taskAssignOutAsync({
              storageBoxId: selectedBoxIdRef.value,
              manageTypeCode: 'CTUNpFullStockOut',
              endCellCode: '12002', //设置默认出库口
              reload,
            });
          },
        });
      };

      return {
        registerTable,
        handleTaskAssignOut,
        registerCreateEmptyBoxOutModal,
        openCreateEmptyBoxOutModal,
        onSelectChange,
        t,
        reload,
      };
    },
  });
</script>
