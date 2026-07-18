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
          
          <!-- <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="cancleTask"
            v-auth="'WarehouseManagement.StockTaskManagement.Update'"
          >
            {{ t('取消任务') }}
          </a-button> -->
          
          <!-- <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="xunicomplete"
            v-auth="'WarehouseManagement.StockTaskManagement.Update'"
          >
            {{ t('虚拟完成') }}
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
                label: t('common.editText'),
                onClick: handleEdit.bind(null, record),
              },
            ]"
            :dropDownActions="[
              {
                auth: 'WarehouseManagement.AgvTaskManagement.Delete',
                label: t('common.delText'),
                onClick: handleDelete.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
      <CreateAgvTask
        @register="registerCreateAgvTaskModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
      <EditAgvTask
        @register="registerEditAgvTaskModal"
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
  import { tableColumns, searchFormSchema, getTableListAsync, deleteAgvTaskAsync,taskCompletedAsync,executeTaskAsync,cancleTaskAsync,ctucallBack } from './AgvTask';
  import { useModal } from '/@/components/Modal';
  import CreateAgvTask from './CreateAgvTask.vue';
  import EditAgvTask from './EditAgvTask.vue';
  import { message } from 'ant-design-vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'AgvTask',
    components: {
      BasicTable,
      TableAction,
      CreateAgvTask,
      EditAgvTask,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerCreateAgvTaskModal, { openModal: openCreateAgvTaskModal }] = useModal();

      const [registerEditAgvTaskModal, { openModal: openEditAgvTaskModal }] = useModal();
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
          api: getTableListAsync,
          showTableSetting: true,
          useSearchForm: true,
          bordered: true,
          canResize: true,
          showIndexColumn: false,
          rowKey: 'id', //设置选择项的key
          rowSelection: { type: 'radio' }, // 可尝试其它设置
          clearSelectOnPageChange: true, //换页时清空行选择
          //maxHeight: 300,
          //indentSize: 5,
          //pagination: { pageSize: 5, pageSizeOptions: ['5'] },
          // actionColumn: {
          //   width: 120,
          //   title: t('common.action'),
          //   dataIndex: 'action',
          //   slots: {
          //     customRender: 'action',
          //   },
          //   fixed: 'right',
          // },
        });
      // let selectRows = [];
      //勾选事件
      const onSelectChange = async ({ rows }) => {
        console.log(rows);
        if (rows.length > 0) {
          selectedBoxIdRef.value = rows[0].id;
          // selectRows = rows;
          console.log(rows[0].id);
        } else {
          // selectRows = [];
          selectedBoxIdRef.value = '';
        }
      };

      // 编辑用户
      const handleEdit = (record: Recordable) => {
        openEditAgvTaskModal(true, {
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
              await deleteAgvTaskAsync({ id: record.id, reload });
            },
          });
        }
      };

      async function completeTask() {
        
        if (getSelectRows().length == 0) {
          message.error('请先选择任务')
          return;
        }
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
      async function cancleTask() {
        
        if (getSelectRows().length == 0) {
          message.error('请先选择任务')
          return;
        }
        let msg = t('是否取消任务');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await cancleTaskAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }
      
      async function executeTask() {
        if (getSelectRows().length == 0) {
          message.error('请先选择任务')
          return;
        }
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
      
      async function callBack() {
        if (getSelectRows().length == 0) {
          message.error('请先选择任务')
          return;
        }
        let msg = t('是否回调完成');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await ctucallBack({ agvTaskId: getSelectRows()[0].taskCode, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }

      return {
        registerTable,
        handleEdit,
        handleDelete,
        registerCreateAgvTaskModal,
        openCreateAgvTaskModal,
        registerEditAgvTaskModal,
        onSelectChange,
        t,
        reload,
        getSelectRows,
        clearSelectedRowKeys,
        getSelectRowKeys,
        executeTask,
        completeTask,
        cancleTask,
        callBack,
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
