<template>
  <div>
    <BasicTable @register="registerTable" size="small">
      <template #tableTitle>
        <a-space wrap :size="16">
          <span title="统计当前仓库 1–8 排无货且运行状态可用的货架库位，不受列表筛选和分页影响。">
            来料仓库（1–8 排）空闲可用库位：<strong>{{ incomingAvailableRackCount ?? '--' }}</strong> 个
          </span>
          <span title="统计当前仓库 9–15 排无货且运行状态可用的货架库位，不受列表筛选和分页影响。">
            热处理仓库（9–15 排）空闲可用库位：<strong>{{ heatTreatmentAvailableRackCount ?? '--' }}</strong> 个
          </span>
          <a-button
            size="small"
            preIcon="ant-design:reload-outlined"
            :loading="availableRackCountLoading"
            title="刷新来料仓库和热处理仓库的空闲可用库位数量"
            @click="reload()"
          >
            刷新
          </a-button>
        </a-space>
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
      const incomingAvailableRackCount = ref<number>();
      const heatTreatmentAvailableRackCount = ref<number>();
      // 列表请求同时更新两项统计，加载期间防止重复点击刷新。
      const availableRackCountLoading = ref(false);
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
          availableRackCountLoading.value = true;
          incomingAvailableRackCount.value = undefined;
          heatTreatmentAvailableRackCount.value = undefined;
          try {
            const result = await getTableListAsync(params);
            incomingAvailableRackCount.value = result.incomingAvailableRackCount;
            heatTreatmentAvailableRackCount.value = result.heatTreatmentAvailableRackCount;
            return result;
          } finally {
            availableRackCountLoading.value = false;
          }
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
        incomingAvailableRackCount,
        heatTreatmentAvailableRackCount,
        availableRackCountLoading,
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
