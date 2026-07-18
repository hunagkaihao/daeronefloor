<template>
  <div class="components-input-demo-presuffix">
    
    <a-row style="height: 700px">
      <BasicTable @register="registerTable"  @edit-end="handleEditEnd">
        <template #toolbar>
          
          <a-button
        @click="createOut"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('创建出库') }}
      </a-button>
        </template>
        <template #action="{ record }">
          <TableAction
            :actions="[
              {
                icon: 'ant-design:delete-outlined',
                //label: t('common.delText'),
                onClick: handleDelete.bind(null, record),
              },
            ]"
          />
        </template>
      </BasicTable>
    </a-row>

    <!-- <a-row style="margin:10px">
    <a-input
            v-model:value="Scell"
            placeholder="设置出库库位"
            allowClear
            
            style="width: 180px"
          >
          </a-input>
          </a-row>
    <a-row>
      
      <a-button
        @click="reset"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('重置') }}
      </a-button>
    </a-row> -->
   
  </div>
</template>
<script lang="ts">
  import { computed, reactive, Ref, unref, UnwrapRef } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { defineComponent, ref } from 'vue';
  import { ScanOutlined } from '@ant-design/icons-vue';
  import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
  import { useI18n } from '/@/hooks/web/useI18n';

  import { ApiSelect } from '/@/components/Form';

  import moment from 'moment';
  import {
    tableColumns,
    searchFormSchema,
    getGoodsByCodeAsync,
    DataItem,
    getSelectOptionsAsync,
    createPickOut,
    pickAssign,
    getCustomTableList,
  } from './OrderOut';
  import {
    PagingGoodsListInput,
    PickAssignDto,
    StorageBoxDetailDto,
  } from '/@/services/ServiceProxies';
  import { useUserStore } from '/@/store/modules/user';
  import { message } from 'ant-design-vue';
  export default defineComponent({
    name: 'PickOut',
    components: {
      ScanOutlined,
      BasicTable,
      TableAction,
      ApiSelect,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const userStore = useUserStore();
      let boxCode = ref<string>('');
        let GoodsProperty1 = ref<string>('');
      let goodsCodeNo = ref<string>('');
      let activeKey = ref<string>('1');
      let tabName2 = ref<string>('已上架(0)');
      let selectGoods = ref<string>('');
      // let tableDataSource = ref<DataItem[]>([]);
      let tableDataSource = reactive<DataItem[]>([]);
      let myExpandedRowKeys = ref<string[]>([]);
        let Scell = ref<string>('');

      let innerData = reactive<PickAssignDto[][]>([]);

      const keyword = ref<string>('');
      const searchParams = computed<Recordable>(() => {
        return { keyword: unref(keyword) };
      });
      function onSearch(value: string) {
        keyword.value = value;
      }
      
      // table配置
      const [registerTable, { reload, getRawDataSource, getDataSource, setTableData,clearSelectedRowKeys,getSelectRows

}] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
          //resetFunc: reset,
          // submitFunc: mysubmit,
        },
        api: customGetTableListAsync,
        //dataSource: tableDataSource,
        showTableSetting: false,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: false,
        rowKey: 'id', //设置选择项的key
        rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 450,
        
      });

      async function customGetTableListAsync(params) {
          clearSelectedRowKeys(); //解决刷新后数据不同步的问题
          return await getCustomTableList(params);
        }
      // 删除用户
      const handleDelete = async (record: Recordable) => {
        let data = getRawDataSource<any>();
        // console.log(record);
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            // await deleteShelfAsync({ id: record.id, reload });
            let aaa = data.items as DataItem[];
            let selectIndex = aaa.findIndex((f) => f.goodsCode == record.goodsCode);
            aaa.splice(selectIndex, 1);
            console.log(aaa);
            // deleteSelectRowByKey('12');
          },
        });
      };
      async function handleEditEnd({ record, index, key, value }: Recordable) {
        console.log(record, index, key, value);

        // tableDataSource.value.splice(index, 1, record);
        console.log('aaa', tableDataSource, myExpandedRowKeys);
        let params: any = { goodsId: record.goodsId, requestQty: value };
        // let interDataItem: InterDataItem[] = [
        //   { boxCode: 'aa', cellCode: 'bb', createDate: '2022-6-1', quantity: 1 },
        // ];
        let returnData = await pickAssign(params);
        let interDataItem: PickAssignDto[] = returnData.pickAssignDtoList as PickAssignDto[];
        console.log(interDataItem);
        innerData[index] = interDataItem;
        // tableDataSource.value.splice(index, 1, record);
        record.availableQty = returnData.sum;
        tableDataSource.splice(index, 1, record);
        return false;
      }
      interface DemoOptionsItem {
        label: string;
        value: string;
      }
      async function optionsListApi(params) {
        console.log(params);
        if (params.keyword === '') {
          return;
        }
        let inputParams: PagingGoodsListInput = new PagingGoodsListInput();
        inputParams.goodsName = params.keyword;
        return (await getSelectOptionsAsync(inputParams)) as DemoOptionsItem[];
      }


      /**
       * 创建拣选出库
       */
      async function createOut() {
        let b = getSelectRows() as StorageBoxDetailDto[]
        // if (Scell.value == '') {
        //   message.warn(t('出库库位为空'));
        //   return;
        // }
        if(b.length == 0){
          message.warn(t('请先选择物料'));
          return;
        }
        let params: PickAssignDto[] = new Array<PickAssignDto>();
        for (let index = 0; index < b.length; index++) {
            let a = new PickAssignDto()
            a.boxCode = b[index].storageBoxBarcode
            a.goodsId = b[index].goodsId
            a.storageBoxId = b[index].storageBoxId
            a.storageDetailId = b[index].id
            a.quantity = b[index].quantity
            a.goodsProperty1 = b[index].goodsProperty1
            params.push(a);   
        }
        clearSelectedRowKeys();
        //console.log(params);
        await createPickOut(params).then(() => {
          message.success(t('创建拣选出库成功'));
        });
      }

      function reset() {
        goodsCodeNo.value = '';
        selectGoods.value = '';
        // tableDataSource.value = [];

        for (let index = 0; index < innerData.length; index++) {
          innerData[index] = [];
        }
        tableDataSource.splice(0, tableDataSource.length);
        setTableData(tableDataSource);
        // setTableData([]);
      }



     

  

      return {
        Scell,
        registerTable,
        t,
        handleDelete,
        reload,
        boxCode,
        goodsCodeNo,
        activeKey,
        tabName2,
        createOut,
        reset,
        searchParams,
        onSearch,
        optionsListApi,
        selectGoods,
        handleEditEnd,
        tableDataSource,
        innerData,
        myExpandedRowKeys,
        GoodsProperty1,
        getSelectRows,

      };
    },
  });
</script>
