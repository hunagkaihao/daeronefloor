<template>
  <div>
    <a-row style="height: 50%">
      <BasicTable @register="registerTable" @selection-change="onSelectChange" size="small">
        <template #toolbar>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="openCreateShelfModal"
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
              {
                icon: 'ant-design:edit-outlined',
                auth: 'WarehouseManagement.CellManagement.Update',
                label: t('料箱上架'),
                onClick: handleBlindBox.bind(null, record),
              },
              {
                icon: 'ant-design:edit-outlined',
                auth: 'WarehouseManagement.CellManagement.Update',
                label: t('绑库位'),
                onClick: handleBindCell.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
    </a-row>
    <a-row style="height: 50%">
      <BasicTable @register="registerDetailTable" size="small">
        <template #action="{ record }">
          <TableAction
            :actions="[
              {
                auth: 'WarehouseManagement.CellManagement.Delete',
                label: t('common.delText'),
                onClick: handleDeleteDetail.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
    </a-row>
    <CreateShelf
      @register="registerCreateShelfModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
    <EditShelf
      @register="registerEditShelfModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
    <BlindBox
      @register="registerBlindBoxModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
    <BindCell
      @register="registerBindCellModal"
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
    deleteShelfAsync,
    tableDetailColumns,
    getDetaiTableListAsync,
    deleteShelfDetailAsync,
  } from './Shelf';
  import { useModal } from '/@/components/Modal';
  import CreateShelf from './CreateShelf.vue';
  import EditShelf from './EditShelf.vue';
  import BlindBox from './BlindBox.vue';
  import BindCell from './BindCell.vue';
  import { message } from 'ant-design-vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'Shelf',
    components: {
      BasicTable,
      TableAction,
      CreateShelf,
      EditShelf,
      BlindBox,
      BindCell,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerCreateShelfModal, { openModal: openCreateShelfModal }] = useModal();

      const [registerEditShelfModal, { openModal: openEditShelfModal }] = useModal();
      const [registerBlindBoxModal, { openModal: openBlindBoxModal }] = useModal();
      const [registerBindCellModal, { openModal: openBindCellModal }] = useModal();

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
        rowKey: 'id', //设置选择项的key
        rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 300,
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
      const selectedBoxIdRef = ref('');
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
        actionColumn: {
          width: 150,
          title: t('common.action'),
          dataIndex: 'action',
          slots: { customRender: 'action' },
        },
      });
      async function getPageDetaiTableListAsync(params) {
        if (selectedBoxIdRef.value == '') {
          return [];
        }
        params.shelfId = selectedBoxIdRef.value;
        return await getDetaiTableListAsync(params);
      }
      // 编辑用户
      const handleEdit = (record: Recordable) => {
        openEditShelfModal(true, {
          record: record,
        });
      };
      // 绑定容器
      const handleBlindBox = (record: Recordable) => {
        openBlindBoxModal(true, {
          record: record,
        });
      };
      // 绑定容器
      const handleBindCell = (record: Recordable) => {
        openBindCellModal(true, {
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
            await deleteShelfAsync({ id: record.id, reload });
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
            await deleteShelfDetailAsync({
              id: selectedBoxIdRef.value,
              shelfDetailId: record.id,
              reloadDetail,
            });
          },
        });
      };

      return {
        registerTable,
        onSelectChange,
        registerDetailTable,
        handleEdit,
        handleBlindBox,
        handleBindCell,
        handleDelete,
        handleDeleteDetail,
        registerCreateShelfModal,
        openCreateShelfModal,
        registerEditShelfModal,
        registerBlindBoxModal,
        registerBindCellModal,
        t,
        reload,
        reloadDetail,
      };
    },
  });
</script>
