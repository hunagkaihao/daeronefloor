<template>
    <div>
      <BasicTable @register="registerTable" size="small">
        <template #toolbar>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="openCreateWareModal"
            v-auth="'WarehouseManagement.CellManagement.Create'"
          >
            {{ t('common.createText') }}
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
                auth: 'WarehouseManagement.CellManagement.Update',
                label: t('common.editText'),
                onClick: handleEdit.bind(null, record),
              },
            ]"
            :dropDownActions="[
              {
                auth: 'WarehouseManagement.CellManagement.Delete',
                label: t('common.delText'),
                onClick: handleDelete.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
      <CreateWare
        @register="registerCreateWareModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
      <EditWare
        @register="registerEditCellModal"
        @reload="reload"
        :bodyStyle="{ 'padding-top': '0' }"
      />
    </div>
  </template>
  
  <script lang="ts">
    import { defineComponent } from 'vue';
    import { useMessage } from '/@/hooks/web/useMessage';
    import { BasicTable, useTable, TableAction } from '/@/components/Table';
    import { WareColumns, WaresearchFormSchema, getWareListAsync, deleteCellAsync } from './Ware';
    import { useModal } from '/@/components/Modal';
    import CreateWare from './CreateWare.vue';
    import EditWare from './EditWare.vue';
    import { message } from 'ant-design-vue';
    import { useI18n } from '/@/hooks/web/useI18n';
    import { Tag } from 'ant-design-vue';
    export default defineComponent({
      name: 'Cell',
      components: {
        BasicTable,
        TableAction,
        CreateWare,
        EditWare,
        Tag,
      },
      setup() {
        const { createConfirm } = useMessage();
        const { t } = useI18n();
        const [registerCreateWareModal, { openModal: openCreateWareModal }] = useModal();
  
        const [registerEditCellModal, { openModal: openEditCellModal }] = useModal();
  
        // table配置
        const [registerTable, { reload }] = useTable({
          columns: WareColumns,
          formConfig: {
            labelWidth: 70,
            schemas: WaresearchFormSchema,
          },
          api: getWareListAsync,
          showTableSetting: true,
          useSearchForm: true,
          bordered: true,
          canResize: true,
          showIndexColumn: true,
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
  
        // 编辑用户
        const handleEdit = (record: Recordable) => {
          openEditCellModal(true, {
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
                await deleteCellAsync({ id: record.id, reload });
              },
            });
          }
        };
  
        return {
          registerTable,
          handleEdit,
          handleDelete,
          registerCreateWareModal,
          openCreateWareModal,
          registerEditCellModal,
          t,
          reload,
        };
      },
    });
  </script>
  