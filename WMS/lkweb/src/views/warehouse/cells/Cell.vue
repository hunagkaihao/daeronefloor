<template>
  <div>
    <BasicTable @register="registerTable" size="small">
      <template #tableTitle>
        <span title="统计当前仓库全部无货且可用的货架库位，排除输送线、备料点、基准面、热处理及委外点位。">
          空闲可用货架库位：<strong>{{ availableRackCount ?? '--' }}</strong> 个
        </span>
      </template>
      <template #toolbar>
        <a-button
          preIcon="ant-design:plus-circle-outlined"
          type="primary"
          @click="openCreateCellModal"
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
      <template #cellStatus="{ record }">
        <span :style="{ color: record.cellStatus === 'Have' ? 'red' : '' }">
          {{ cellStatusSelectItem.filter((f) => f.value == record.cellStatus)[0]?.label }}
        </span>
      </template>
      <template #runStatus="{ record }">
        <span :style="{ color: record.runStatus === 'Selected' ? 'red' : '' }">
          {{ runStatusSelectItem.filter((f) => f.value == record.runStatus)[0]?.label }}
        </span>
      </template>
      <template #runStatusAction="{ record }">
        <a-space :size="4">
          <a-button
            type="link"
            size="small"
            v-auth="'WarehouseManagement.CellManagement.Update'"
            :disabled="record.runStatus === 'Enable'"
            @click="handleRunEnable(record)"
          >
            启动
          </a-button>
          <a-button
            type="link"
            size="small"
            danger
            v-auth="'WarehouseManagement.CellManagement.Update'"
            :disabled="record.runStatus === 'Disable'"
            @click="handleRunDisable(record)"
          >
            禁用
          </a-button>
        </a-space>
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
    <CreateCell
      @register="registerCreateCellModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
    <EditCell
      @register="registerEditCellModal"
      @reload="reload"
      :bodyStyle="{ 'padding-top': '0' }"
    />
  </div>
</template>

<script lang="ts">
  import { defineComponent, reactive, ref } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { BasicTable, useTable, TableAction } from '/@/components/Table';
  import {
    tableColumns,
    searchFormSchema,
    getTableListAsync,
    deleteCellAsync,
    updateCellRunStatusByCodeAsync,
    cellStatusSelectItem,
    runStatusSelectItem,
  } from './Cell';
  import { useModal } from '/@/components/Modal';
  import CreateCell from './CreateCell.vue';
  import EditCell from './EditCell.vue';
  import { message } from 'ant-design-vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { FormSchema } from '/@/components/Table';
  import{ useUserStore } from '/@/store/modules/user'
  import { Tag } from 'ant-design-vue';
  
  export default defineComponent({
    name: 'Cell',
    components: {
      BasicTable,
      TableAction,
      CreateCell,
      EditCell,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      // 每次列表刷新同步读取后端的全仓统计；请求未完成或失败时不展示旧数量。
      const availableRackCount = ref<number>();
      const [registerCreateCellModal, { openModal: openCreateCellModal }] = useModal();
      const cellStore = useUserStore()
      const [registerEditCellModal, { openModal: openEditCellModal }] = useModal();
      //console.log(cellStore.getWare)

    //   const searchFormSchema: FormSchema[] = reactive([
    //   {
    //     field: 'filter',
    //     label: t('routes.warehouse.cellManagement_cellCode'),
    //     component: 'Input',
    //     colProps: { span: 8 },
    //   },
    //   {
    //     field: 'Warehouseld',
    //     label: t('所属仓库'),
    //     component: 'Select',
    //     defaultValue:cellStore.getCell,
    //     colProps: { span: 8 },
    //     componentProps:{
    //       options: [
    //     {
    //       label: cellStore.getWare[0].warename,
    //       value: cellStore.getWare[0].wareid,
    //     },
    //     {
    //       label: cellStore.getWare[1].warename,
    //       value: cellStore.getWare[1].wareid,
    //     },
    //     {
    //       label: cellStore.getWare[2].warename,
    //       value: cellStore.getWare[2].wareid,
    //     },
    //   ],
    //     }
    //   },
    // ]);
      // table配置
      const [registerTable, { reload }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
        },
        api: async (params) => {
          availableRackCount.value = undefined;
          const result = await getTableListAsync(params);
          availableRackCount.value = result.availableRackCount;
          return result;
        },
        showTableSetting: true,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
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

      const handleRunEnable = (record: Recordable) => {
        const code = record.cellCode as string | undefined;
        if (!code) {
          message.warning('库位编码为空');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: '确认启动该库位（运行状态：Enable）？',
          onOk: async () => {
            await updateCellRunStatusByCodeAsync({ cellCode: code, runStatus: 'Enable', reload });
          },
        });
      };

      const handleRunDisable = (record: Recordable) => {
        const code = record.cellCode as string | undefined;
        if (!code) {
          message.warning('库位编码为空');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: '确认禁用该库位（运行状态：Disable）？',
          onOk: async () => {
            await updateCellRunStatusByCodeAsync({ cellCode: code, runStatus: 'Disable', reload });
          },
        });
      };

      return {
        availableRackCount,
        registerTable,
        handleEdit,
        handleDelete,
        handleRunEnable,
        handleRunDisable,
        registerCreateCellModal,
        openCreateCellModal,
        registerEditCellModal,
        t,
        reload,
        cellStatusSelectItem,
        runStatusSelectItem,
      };
    },
  });
</script>
