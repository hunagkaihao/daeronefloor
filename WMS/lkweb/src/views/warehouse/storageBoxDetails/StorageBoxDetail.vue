<template>
  <div>
    <a-row style="height: 40%">
      <BasicTable
        @register="registerTable"
        @selection-change="onSelectChange"
        :clickToRowSelect="true"
        size="small"
      >
        <!-- <template #toolbar> </template> -->
      </BasicTable>
    </a-row>
    <a-row style="height: 50%; margin-left: 15px; margin-right: 15px">
      <BasicTable @register="detailTable" size="small" />
    </a-row>

  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { BasicTable, useTable } from '/@/components/Table';
  import { tableColumns,tabledetailColumns, searchFormSchema, getTableListAsync,getDetaiTableListAsync } from './StorageBoxDetail';
  import { useModal } from '/@/components/Modal';
  // import CreateStorageBoxDetail from './CreateStorageBoxDetail.vue';
  // import EditStorageBoxDetail from './EditStorageBoxDetail.vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag } from 'ant-design-vue';
  export default defineComponent({
    name: 'StorageBoxDetail',
    components: {
      BasicTable,
      // CreateStorageBoxDetail,
      // EditStorageBoxDetail,
      Tag,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      var selectedBoxIdRef :any;
      // const [registerCreateStorageBoxDetailModal, { openModal: openCreateStorageBoxDetailModal }] = useModal();

      // const [registerEditStorageBoxDetailModal, { openModal: openEditStorageBoxDetailModal }] = useModal();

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
        rowSelection: { type: 'radio' },
        clearSelectOnPageChange: true, //换页时清空行选择
        maxHeight: 250,
      });

      const onSelectChange = async ({ rows }) => {
        // console.log(rows);
        if (rows.length > 0) {
          console.log(rows[0]);
          selectedBoxIdRef = rows[0];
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

      const [detailTable, { reload:reloadDetail }] = useTable({
        columns: tabledetailColumns,
        api: getPageDetaiTableListAsync,
        // useSearchForm: true,
        showTableSetting: true,
        showIndexColumn: true,
        bordered: true,
        canResize: true,
      });

      async function getPageDetaiTableListAsync(params) {
        if (selectedBoxIdRef == '') {
          return [];
        }
        params.goodsProperty1 = selectedBoxIdRef.goodsProperty1;
        params.goodsProperty2 = selectedBoxIdRef.goodsProperty2;
        params.goodsCode = selectedBoxIdRef.goodsCode;
        return await getDetaiTableListAsync(params);
      }


      return {
        onSelectChange,
        registerTable,
        detailTable,
        t,
        reload,
        reloadDetail,
      };
    },
  });
</script>
