<template>
  <div class="storage-box-page">
    <a-row :gutter="10">
      <a-col :span="12" :xs="24" :lg="12">
        <BasicTable
          class="storage-box-query-table"
          @register="registerTable"
          @selection-change="onSelectChange"
          :clickToRowSelect="true"
          size="small"
        >
          <template #toolbar>
            <a-button
              @click="handleOpenBindCell"
              v-auth="'WarehouseManagement.StorageBoxManagement.Update'"
              :disabled="!selectedBoxCodeRef"
            >
              {{ t('容器绑定') }}
            </a-button>
            <a-button
              @click="handleOpenUnbindCell"
              v-auth="'WarehouseManagement.StorageBoxManagement.Update'"
              :disabled="!selectedBoxCodeRef"
            >
              {{ t('容器解绑') }}
            </a-button>
            <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="openCreateStorageBoxModal"
              v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
            >
              {{ t('common.createText') }}
            </a-button>
            <!-- <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="handleAGVTaskAssign"
              v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
            >
              {{ t('AGV任务') }}
            </a-button> -->
            <!-- <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="handleTaskAssign"
              v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
            >
              {{ t('routes.stockTask.btn_taskAssign') }}
            </a-button>
            <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="handleTaskAssignOut"
              v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
            >
              {{ t('出库任务') }}
            </a-button> -->
            <!-- <a-button
              preIcon="ant-design:plus-circle-outlined"
              type="primary"
              @click="openImportStorageBoxModal"
              v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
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
                  auth: 'WarehouseManagement.StorageBoxManagement.Update',
                  //label: t('common.editText'),
                  onClick: handleEdit.bind(null, record),
                },
              ]"
              :dropDownActions="[
                {
                  auth: 'WarehouseManagement.StorageBoxManagement.Delete',
                  label: t('common.delText'),
                  onClick: handleDelete.bind(null, record),
                },
              ]"
            />
          </template>
        </BasicTable>
      </a-col>
      <a-col :span="12" :xs="24" :lg="12" class="storage-box-detail-col">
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

          <!-- <template #action="{ record }">
            <TableAction
              :actions="[
                {
                  icon: 'ant-design:edit-outlined',
                  auth: 'WarehouseManagement.StorageBoxManagement.Update',
                  label: t('common.editText'),
                  onClick: handleEdit.bind(null, record),
                },
                {
                  icon: 'ic:outline-delete-outline',
                  auth: 'WarehouseManagement.StorageBoxManagement.Delete',
                  label: t('common.delText'),
                  onClick: handleDeleteDetail.bind(null, record),
                },
              ]"
            />
          </template> -->
        </BasicTable>
        <CreateStorageBox
          @register="registerCreateStorageBoxModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <EditStorageBox
          @register="registerEditStorageBoxModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <ImportStorageBox
          @register="registerImportStorageBoxModal"
          @reload="reload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <BindStorageBoxCell
          @register="registerBindStorageBoxCellModal"
          @reload="handleCellBindReload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
        <UnbindStorageBoxCell
          @register="registerUnbindStorageBoxCellModal"
          @reload="handleCellBindReload"
          :bodyStyle="{ 'padding-top': '0' }"
        />
      </a-col>
    </a-row>
  </div>
</template>

<style lang="less" scoped>
  /* 左侧表格：查询条间距与控件观感（class 挂在 BasicTable 根节点） */
  :deep(.storage-box-query-table) {
    .ant-form {
      padding: 14px 16px 12px;
      overflow-x: auto;
      overflow-y: hidden;
    }

    .ant-form > .ant-row {
      flex-wrap: nowrap !important;
    }

    .ant-form-item {
      margin-bottom: 0;
    }

    .ant-input-affix-wrapper,
    .ant-input {
      border-radius: 6px;
    }

    .ant-col .ant-form-item-label > label {
      height: 32px;
      line-height: 32px;
    }

    /* 避免 FormAction 内无 label 的 Item 占满整列导致按钮折行 */
    .ant-col .ant-form-item-control {
      max-width: 100%;
    }
  }

  /* 右侧库存明细：更紧凑，避免占满整页 */
  .storage-box-detail-col {
    padding-top: 12px;

    :deep(.ant-table) {
      font-size: 12px;
    }
    :deep(.ant-table-thead > tr > th),
    :deep(.ant-table-tbody > tr > td) {
      padding: 6px 8px;
    }
    :deep(.ant-table-tbody > tr > td) {
      line-height: 1.35;
    }
  }
</style>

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
    deleteStorageBoxAsync,
    deleteStorageBoxDetailAsync,
    taskAssignAsync,
    taskAssignOutAsync,
    agvTaskAssignAsync,
  } from './StorageBox';
  import { useModal } from '/@/components/Modal';
  import CreateStorageBox from './CreateStorageBox.vue';
  import EditStorageBox from './EditStorageBox.vue';
  import ImportStorageBox from './ExcelImport.vue';
  import BindStorageBoxCell from './BindStorageBoxCell.vue';
  import UnbindStorageBoxCell from './UnbindStorageBoxCell.vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'StorageBox',
    components: {
      BasicTable,
      TableAction,
      CreateStorageBox,
      EditStorageBox,
      Tag,
      ImportStorageBox,
      BindStorageBoxCell,
      UnbindStorageBoxCell,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerCreateStorageBoxModal, { openModal: openCreateStorageBoxModal }] = useModal();

      const [registerEditStorageBoxModal, { openModal: openEditStorageBoxModal }] = useModal();
      const [registerImportStorageBoxModal, { openModal: openImportStorageBoxModal }] = useModal();
      const [registerBindStorageBoxCellModal, { openModal: openBindCellModal }] = useModal();
      const [registerUnbindStorageBoxCellModal, { openModal: openUnbindCellModal }] = useModal();
      const selectedBoxIdRef = ref('');
      const selectedBoxCodeRef = ref('');
      const selectedCellCodeRef = ref('');
      // table配置
      const [registerTable, { reload }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 88,
          labelAlign: 'right' as const,
          compact: true,
          showAdvancedButton: false,
          /* 不换行：8+8+8=24，输入与查询/重置强制同一行 */
          rowProps: {
            wrap: false,
            gutter: [12, 0],
            align: 'middle',
          },
          actionColOptions: {
            span: 8,
            style: {
              textAlign: 'right' as const,
              display: 'flex' as const,
              justifyContent: 'flex-end' as const,
              alignItems: 'center' as const,
              flexShrink: 0,
            },
          },
          schemas: searchFormSchema,
        },
        api: getTableListAsync,
        showTableSetting: true,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        rowSelection: { type: 'radio' },
        actionColumn: {
          width: 140,
          title: t('common.action'),
          dataIndex: 'action',
          slots: {
            customRender: 'action',
          },
          fixed: 'right',
        },
      });

      //勾选事件
      const onSelectChange = async ({ rows }) => {
        console.log(rows);
        if (rows.length > 0) {
          selectedBoxIdRef.value = rows[0].id;
          selectedBoxCodeRef.value = rows[0].storageBoxBarcode;
          selectedCellCodeRef.value = rows[0].cellCode;
        } else {
          selectedBoxIdRef.value = '';
          selectedBoxCodeRef.value = '';
          selectedCellCodeRef.value = '';
        }

        // rows[0] is undefined
        // selectedDataDictionaryIdRef.value = rows[0].id;
        // reload();
        reloadDetail();
      };

      const [registerDetailTable, { reload: reloadDetail }] = useTable({
        columns: tableDetailColumns,
        api: getPageDetaiTableListAsync,
        showTableSetting: true,
        showIndexColumn: true,
        indexColumnProps: {
          width: 44,
          align: 'center',
        },
        bordered: true,
        canResize: true,
        scroll: { x: 450 },
        showSummary: true,
        summaryFunc: (tableData: Recordable[]) => {
          const total = (tableData || []).reduce((sum, row) => {
            const q = Number(row.quantity);
            return sum + (Number.isFinite(q) ? q : 0);
          }, 0);
          return [
            {
              _index: '合计',
              storageBoxBarcode: '',
              goodsProperty1: '',
              goodsCode: '',
              goodsName: '',
              quantity: total,
            },
          ];
        },
      });
      async function getPageDetaiTableListAsync(params) {
        if (selectedBoxIdRef.value == '') {
          return [];
        }
        params.storageBoxId = selectedBoxIdRef.value;
        return await getDetaiTableListAsync(params);
      }
      // 编辑用户
      const handleEdit = (record: Recordable) => {
        openEditStorageBoxModal(true, {
          record: record,
        });
      };

      // 删除用户
      const handleDelete = async (record: Recordable) => {
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await deleteStorageBoxAsync({ id: record.id, reload });
          },
        });
      };

      //删除明细
      const handleDeleteDetail = async (record: Recordable) => {
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await deleteStorageBoxDetailAsync({
              id: record.id,
              storageBoxId: selectedBoxIdRef.value,
              reloadDetail,
            });
          },
        });
      };

      //下达任务
      const handleAGVTaskAssign = async () => {
        let msg = t('routes.stockTask.btn_taskAssign');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await agvTaskAssignAsync({
              storageBoxBarcode: selectedBoxCodeRef.value,
              reload,
            });
          },
        });
      };

      //下达任务
      const handleTaskAssign = async () => {
        let msg = t('routes.stockTask.btn_taskAssign');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await taskAssignAsync({
              storageBoxId: selectedBoxIdRef.value,
              manageTypeCode: 'NPFullStockIn',
              startCellCode: '12001', //设置默认入库口
              reload,
            });
          },
        });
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
              manageTypeCode: 'NpFullStockOut',
              endCellCode: '12002', //设置默认出库口
              reload,
            });
          },
        });
      };

      const handleCellBindReload = () => {
        reload();
        reloadDetail();
      };

      const handleOpenBindCell = () => {
        if (!selectedBoxCodeRef.value) {
          return;
        }
        openBindCellModal(true, {
          storageBoxBarcode: selectedBoxCodeRef.value,
        });
      };

      const handleOpenUnbindCell = () => {
        if (!selectedBoxCodeRef.value) {
          return;
        }
        openUnbindCellModal(true, {
          storageBoxBarcode: selectedBoxCodeRef.value,
          cellCode: selectedCellCodeRef.value,
        });
      };

      return {
        registerTable,
        handleEdit,
        handleDelete,
        handleDeleteDetail,
        handleAGVTaskAssign,
        handleTaskAssign,
        handleTaskAssignOut,
        registerCreateStorageBoxModal,
        openCreateStorageBoxModal,
        registerEditStorageBoxModal,
        openImportStorageBoxModal,
        registerImportStorageBoxModal,
        registerBindStorageBoxCellModal,
        registerUnbindStorageBoxCellModal,
        handleOpenBindCell,
        handleOpenUnbindCell,
        handleCellBindReload,
        selectedBoxCodeRef,
        onSelectChange,
        registerDetailTable,
        t,
        reload,
        reloadDetail,
      };
    },
  });
</script>
