<template>
  <div>
    <a-row style="height: 50%">
      <BasicTable
        @register="registerTable"
        @selection-change="onSelectChange"
        :clickToRowSelect="true"
        size="small"
      >
        <template #toolbar>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="executeTask"
            v-auth="'WarehouseManagement.StockTaskManagement.Update'"
          >
            {{ t('执行任务') }}
          </a-button>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="completeTask"
            v-auth="'WarehouseManagement.StockTaskManagement.Update'"
          >
            {{ t('完成任务') }}
          </a-button>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="cancelTask"
            v-auth="'WarehouseManagement.StockTaskManagement.Update'"
          >
            {{ t('取消任务') }}
          </a-button>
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
                auth: 'WarehouseManagement.StockTaskManagement.Delete',
                label: t('common.delText'),
                onClick: handleDelete.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
    </a-row>
    <a-row style="height: 50%; margin-left: 15px; margin-right: 15px">
      <BasicTable @register="registerDetailTable" size="small">
        <!-- <template #toolbar>
        <a-button
          v-auth="'System.DataDictionaryManagement.Create'"
          preIcon="ant-design:plus-circle-outlined"
          type="primary"
          @click="handleCreate"
        >
          {{ t('common.createText') }}</a-button
        >
      </template> -->

        <template #action="{ record }">
          <TableAction
            :actions="[
              {
                icon: 'ic:outline-delete-outline',
                auth: 'System.DataDictionaryManagement.Delete',
                label: t('common.delText'),
                onClick: handleDelete.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
    </a-row>
  </div>
</template>

<script lang="ts">
  import { defineComponent, ref } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { BasicTable, useTable, TableAction } from '/@/components/Table';
  import {
    tableColumns,
    tableDetailColumns,
    searchFormSchema,
    getTableListAsync,
    getDetaiTableListAsync,
    deleteStockTaskAsync,
    taskCompletedAsync,
    cancelTaskAsync,
    executeTaskAsync,
  } from './CheckTask';
  import { useModal } from '/@/components/Modal';
  import { message } from 'ant-design-vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'CheckTask',
    components: {
      BasicTable,
      TableAction,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const selectedCheckIdRef = ref('');
      const selectedBoxCodeRef = ref('');
      // table配置
      const [registerTable, { reload, getSelectRows, clearSelectedRowKeys, getSelectRowKeys }] =
        useTable({
          columns: tableColumns,
          formConfig: {
            labelWidth: 70,
            schemas: searchFormSchema,
            fieldMapToTime: [['time', ['startCreationTime', 'endCreationTime']]],
          },
          api: customGetTableListAsync,
          showTableSetting: true,
          useSearchForm: true,
          bordered: true,
          canResize: true,
          showIndexColumn: false,
          rowKey: 'id', //设置选择项的key
          rowSelection: { type: 'checkbox' }, // 可尝试其它设置
          clearSelectOnPageChange: true, //换页时清空行选择
          maxHeight: 300,
          indentSize: 5,
          // pagination: { pageSize: 5, pageSizeOptions: ['5'] },
          actionColumn: {
            width: 120,
            title: t('common.action'),
            dataIndex: 'action',
            slots: {
              customRender: 'action',
            },
            fixed: 'right',
          },
        });

      async function customGetTableListAsync(params) {
        clearSelectedRowKeys(); //解决刷新后数据不同步的问题
        return await getTableListAsync(params);
      }
      // let selectRows = [];
      //勾选事件
      const onSelectChange = async ({ rows }) => {
        // clearSelectedRowKeys();
        console.log(rows);
        if (rows.length > 0) {
          selectedCheckIdRef.value = rows[0].planId;
          selectedBoxCodeRef.value = rows[0].stockBarcode;
          // selectRows = rows;
          console.log(rows[0].id);
        } else {
          // selectRows = [];
          selectedCheckIdRef.value = '';
          selectedBoxCodeRef.value = '';
        }

        // rows[0] is undefined
        // selectedDataDictionaryIdRef.value = rows[0].id;
        // reload();
        reloadDetail();
      };

      const [registerDetailTable, { reload: reloadDetail }] = useTable({
        columns: tableDetailColumns,
        // formConfig: {
        //   labelWidth: 120,
        //   schemas: searchFormSchema,
        // },
        api: getPageDetaiTableListAsync,
        // useSearchForm: true,
        showTableSetting: true,
        showIndexColumn: true,
        bordered: true,
        canResize: true,
        // actionColumn: {
        //   width: 150,
        //   title: t('common.action'),
        //   dataIndex: 'action',
        //   slots: { customRender: 'action' },
        // },
      });
      async function getPageDetaiTableListAsync(params) {
        if (selectedCheckIdRef.value == '') {
          return [];
        }
        params.checkId = selectedCheckIdRef.value;
        params.stockBarcode = selectedBoxCodeRef.value;
        return await getDetaiTableListAsync(params);
      }

      async function executeTask() {
        let msg = t('是否执行任务');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await executeTaskAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }
      async function completeTask() {
        let msg = t('是否完成任务');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await taskCompletedAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }
      async function cancelTask() {
        // console.log(getSelectRows());
        let msg = t('是否取消任务');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await cancelTaskAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }

      // 删除用户
      const handleDelete = async (record: Recordable) => {
        if (record.name == 'admin') {
          message.error('admin not delete');
          return;
        } else {
          let msg = t('common.askDelete');
          createConfirm({
            iconType: 'warning',
            title: t('common.tip'),
            content: msg,
            onOk: async () => {
              await deleteStockTaskAsync({ id: record.id, reload });
            },
          });
        }
      };

      return {
        registerTable,
        handleDelete,
        onSelectChange,
        registerDetailTable,
        t,
        reload,
        getSelectRows,
        reloadDetail,
        completeTask,
        cancelTask,
        executeTask,
        clearSelectedRowKeys,
        getSelectRowKeys,
      };
    },
  });
</script>
<style lang="less">
  @border-color: #cecece4d;

  @prefix-cls: ~'@{namespace}-basic-table';

  .@{prefix-cls} {
    .ant-table-body {
      height: 400px;
    }
  }
</style>
