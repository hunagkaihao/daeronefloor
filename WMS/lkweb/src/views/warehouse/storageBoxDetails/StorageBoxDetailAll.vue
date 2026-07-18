<template>
  <div>

      <BasicTable @register="detailTable" size="small" />


  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicTable, useTable } from '/@/components/Table';
  import { tabledetailColumns, searchFormSchema, getDetaiTableListAsync } from './StorageBoxDetail';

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

      const { t } = useI18n();

      const [detailTable, { reload:reloadDetail }] = useTable({
        columns: tabledetailColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
        },
        api: getDetaiTableListAsync,
        showTableSetting: true,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
      });




      return {

        detailTable,
        t,

        reloadDetail,
      };
    },
  });
</script>
