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
            @click="openCreateCheckPlanModal"
          >
            {{ t('common.createText') }}
          </a-button>
          <a-button preIcon="ant-design:plus-circle-outlined" type="primary" @click="executeCheck">
            {{ t('执行计划') }}
          </a-button>
          <a-button preIcon="ant-design:plus-circle-outlined" type="primary" @click="completeCheck">
            {{ t('完成计划') }}
          </a-button>
          <a-button preIcon="ant-design:plus-circle-outlined" type="primary" @click="cancelCheck">
            {{ t('取消计划') }}
          </a-button>
        </template>
        <!-- <template #toolbar> </template> -->
      </BasicTable>
    </a-row>
    <a-row style="height: 50%; margin-left: 15px; margin-right: 15px">
      <BasicTable @register="registerDetailTable" @edit-end="handleEditEnd" size="small" />
    </a-row>
    <CreateCheckPlan
      @register="registerCreateCheckPlanModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { BasicTable, useTable } from '/@/components/Table';
  import {
    tableColumns,
    tableDetailColumns,
    searchFormSchema,
    getTableListAsync,
    getDetaiTableListAsync,
    executeCheckPlanAsync,
    updateRealAmountAsync,
    cancelPlanAsync,
  } from './CheckPlan';
  import { useModal } from '/@/components/Modal';
  import { useI18n } from '/@/hooks/web/useI18n';
  import CreateCheckPlan from './CreateCheckPlan.vue';
  import { UpdateCheckDetailDto } from '/@/services/ServiceProxies';
  //   import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'CheckPlan',
    components: {
      BasicTable,
      CreateCheckPlan,
      //   Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerCreateCheckPlanModal, { openModal: openCreateCheckPlanModal }] = useModal();
      let selectedBoxIdRef = '';
      // table配置
      const [registerTable, { reload, getSelectRows, clearSelectedRowKeys }] = useTable({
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
        showIndexColumn: true,
        rowKey: 'id', //设置选择项的key
        rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        clearSelectOnPageChange: true, //换页时清空行选择
        maxHeight: 300,
        // indentSize: 5,
        // pagination: { pageSize: 5, pageSizeOptions: ['5'] },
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
        // console.log(rows);
        if (rows.length > 0) {
          selectedBoxIdRef = rows[0].id;
          // selectRows = rows;
          console.log(rows[0].id);
        } else {
          // selectRows = [];
          selectedBoxIdRef = '';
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
        if (selectedBoxIdRef == '') {
          return [];
        }
        params.checkId = selectedBoxIdRef;
        return await getDetaiTableListAsync(params);
      }

      async function executeCheck() {
        let msg = t('是否执行盘点计划');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await executeCheckPlanAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }
      async function completeCheck() {
        // let msg = t('是否完成任务');
        // createConfirm({
        //   iconType: 'warning',
        //   title: t('common.tip'),
        //   content: msg,
        //   onOk: async () => {
        //     if (getSelectRows().length > 0) {
        //       await taskCompletedAsync({ id: getSelectRows()[0].id, reload });
        //       clearSelectedRowKeys();
        //     }
        //   },
        // });
      }
      async function cancelCheck() {
        // console.log(getSelectRows());
        let msg = t('是否取消计划');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            if (getSelectRows().length > 0) {
              await cancelPlanAsync({ id: getSelectRows()[0].id, reload });
              clearSelectedRowKeys();
            }
          },
        });
      }
      async function handleEditEnd({ record, index, key, value }: Recordable) {
        console.log(record, index, key, value);
        let params: UpdateCheckDetailDto = new UpdateCheckDetailDto();
        params.id = record.id;
        params.realAmount_1 = value;
        await updateRealAmountAsync(params);
        record.profitLossAmount = record.account - value;
        // reloadDetail();
        return false;
      }

      return {
        registerTable,
        onSelectChange,
        registerDetailTable,
        t,
        reload,
        reloadDetail,
        completeCheck,
        cancelCheck,
        executeCheck,
        registerCreateCheckPlanModal,
        openCreateCheckPlanModal,
        handleEditEnd,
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
