<template>
    <div>
      <a-row>
        <a-col >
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
                @click="openCreateStorageBoxModal"
                v-auth="'WarehouseManagement.StorageBoxManagement.Create'"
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
                  auth: 'WarehouseManagement.StorageBoxManagement.Update',
                  label: t('common.editText'),
                  onClick: handleEdit.bind(null, record),
                },
                {
                  icon: 'ic:outline-delete-outline',
                  auth: 'WarehouseManagement.StorageBoxManagement.Delete',
                  label: t('common.delText'),
                  onClick: handleDelete.bind(null, record),
                },
              ]"
            />
          </template>
          </BasicTable>
        </a-col>
        <a-col :span="15">
          
          <CreateContainerType
            @register="registerCreateStorageBoxModal"
            @reload="reload"
            :bodyStyle="{ 'padding-top': '0' }"
          />
          <EditContainerType
            @register="registerEditStorageBoxModal"
            @reload="reload"
            :bodyStyle="{ 'padding-top': '0' }"
          />
          <ImportStorageBox
            @register="registerImportStorageBoxModal"
            @reload="reload"
            :bodyStyle="{ 'padding-top': '0' }"
          />
        </a-col>
      </a-row>
    </div>
  </template>
  
  <script lang="ts">
    import { defineComponent, ref } from 'vue';
    import { useMessage } from '/@/hooks/web/useMessage';
    import { BasicTable, useTable, TableAction } from '/@/components/Table';
    import {
      tableColumns,
      getTableListAsync,
      del,
    } from './ContainerTypes';
    import { useModal } from '/@/components/Modal';
    import CreateContainerType from './CreateContainerType.vue';
    import EditContainerType from './EditContainerType.vue';
    import ImportStorageBox from './ExcelImport.vue';
    import { message } from 'ant-design-vue';
    import { useI18n } from '/@/hooks/web/useI18n';
    import { Tag } from 'ant-design-vue';
    export default defineComponent({
      name: 'StorageBox',
      components: {
        BasicTable,
        TableAction,
        CreateContainerType,
        EditContainerType,
        Tag,
        ImportStorageBox,
      },
      setup() {
        const { createConfirm } = useMessage();
        const { t } = useI18n();
        const [registerCreateStorageBoxModal, { openModal: openCreateStorageBoxModal }] = useModal();
  
        const [registerEditStorageBoxModal, { openModal: openEditStorageBoxModal }] = useModal();
        const [registerImportStorageBoxModal, { openModal: openImportStorageBoxModal }] = useModal();
        const selectedBoxIdRef = ref('');
        const selectedBoxCodeRef = ref('');
        // table配置
        const [registerTable, { reload }] = useTable({
          columns: tableColumns,
          api: getTableListAsync,
          showTableSetting: true,
          useSearchForm: true,
          bordered: true,
          canResize: true,
          showIndexColumn: false,
          rowSelection: { type: 'checkbox' },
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
            // console.log(rows[0].id);
          } else {
            selectedBoxIdRef.value = '';
            selectedBoxCodeRef.value = '';
          }
  

        };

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
            await del({ id: record.id, reload });
          },
        });
      };
  
       
        
        return {
          registerTable,

          registerCreateStorageBoxModal,
          openCreateStorageBoxModal,
          registerEditStorageBoxModal,
          openImportStorageBoxModal,
          registerImportStorageBoxModal,
          onSelectChange,
          t,
          reload,
          handleEdit,
          handleDelete
        };
      },
    });
  </script>
  