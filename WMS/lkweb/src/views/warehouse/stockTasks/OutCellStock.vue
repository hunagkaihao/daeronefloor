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
            <!-- <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="openCreateStockTaskModal"
              v-auth="'WarehouseManagement.StockTaskManagement.Create'"
            >
              {{ t('common.createText') }}
            </a-button> -->
            <!-- <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="btnUpdateSCell"
              v-auth="'WarehouseManagement.StockTaskManagement.Update'"
            >
              {{ t('routes.stockTask.stockTaskManagement_setStartCell') }}
            </a-button> -->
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
              {{ t('出库确认') }}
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
                  auth: 'WarehouseManagement.StockTaskManagement.Update',
                  label: t('common.editText'),
                  onClick: handleEdit.bind(null, record),
                },
              ]"
              :dropDownActions="[
                {
                  auth: 'WarehouseManagement.StockTaskManagement.Delete',
                  label: t('common.delText'),
                  onClick: handleDelete.bind(null, record),
                },
                {
                  icon: 'ant-design:edit-outlined',
                  auth: 'WarehouseManagement.StockTaskManagement.Update',
                  label: t('routes.stockTask.stockTaskManagement_setStartCell'),
                  onClick: handleUpdateSCell.bind(null, record),
                },
                {
                  icon: 'ant-design:edit-outlined',
                  auth: 'WarehouseManagement.StockTaskManagement.Update',
                  label: t('routes.stockTask.stockTaskManagement_setEndCell'),
                  onClick: handleUpdateECell.bind(null, record),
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
                  icon: 'ant-design:edit-outlined',
                  auth: 'System.DataDictionaryManagement.Update',
                  label: t('common.editText'),
                  onClick: handleEdit.bind(null, record),
                },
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
        <CreateStockTask
          @register="registerCreateStockTaskModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <EditStockTask
          @register="registerEditStockTaskModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <UpdateSCell
          @register="registerUpdateSCellModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <UpdateECell
          @register="registerUpdateECellModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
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
    } from './StockTask';
    import { useModal } from '/@/components/Modal';
    import CreateStockTask from './CreateStockTask.vue';
    import EditStockTask from './EditStockTask.vue';
    import UpdateSCell from './UpdateSCell.vue';
    import UpdateECell from './UpdateECell.vue';
    import { message } from 'ant-design-vue';
    import { useI18n } from '/@/hooks/web/useI18n';
    import { Tag } from 'ant-design-vue';
    export default defineComponent({
      name: 'StockTask',
      components: {
        BasicTable,
        TableAction,
        CreateStockTask,
        EditStockTask,
        UpdateSCell,
        UpdateECell,
        Tag,
      },
      setup() {
        const { createConfirm } = useMessage();
        const { t } = useI18n();
        const [registerCreateStockTaskModal, { openModal: openCreateStockTaskModal }] = useModal();
  
        const [registerEditStockTaskModal, { openModal: openEditStockTaskModal }] = useModal();
        const [registerUpdateSCellModal, { openModal: openUpdateSCellModal }] = useModal();
        const [registerUpdateECellModal, { openModal: openUpdateECellModal }] = useModal();
        const selectedBoxIdRef = ref('');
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
            selectedBoxIdRef.value = rows[0].id;
            // selectRows = rows;
            console.log(rows[0].id);
          } else {
            // selectRows = [];
            selectedBoxIdRef.value = '';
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
          if (selectedBoxIdRef.value == '') {
            return [];
          }
          params.stockTaskId = selectedBoxIdRef.value;
          return await getDetaiTableListAsync(params);
        }
        // 编辑用户
        const handleEdit = (record: Recordable) => {
          openEditStockTaskModal(true, {
            record: record,
          });
        };
  
        const handleUpdateSCell = (record: Recordable) => {
          openUpdateSCellModal(true, {
            record: record,
          });
        };
        function btnUpdateSCell() {
          // clearSelectedRowKeys();
          // console.log(getSelectRowKeys());
          let selectRows = getSelectRows();
          console.log(selectRows);
          if (selectRows.length > 0) {
            openUpdateSCellModal(true, {
              record: selectRows[0],
            });
          }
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
  
        const handleUpdateECell = (record: Recordable) => {
          openUpdateECellModal(true, {
            record: record,
          });
        };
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
          handleEdit,
          handleUpdateSCell,
          handleUpdateECell,
          handleDelete,
          registerCreateStockTaskModal,
          openCreateStockTaskModal,
          registerEditStockTaskModal,
          registerUpdateSCellModal,
          registerUpdateECellModal,
          openUpdateSCellModal,
          onSelectChange,
          registerDetailTable,
          t,
          reload,
          getSelectRows,
          reloadDetail,
          btnUpdateSCell,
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
  