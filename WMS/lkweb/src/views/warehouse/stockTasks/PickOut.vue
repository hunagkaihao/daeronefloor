<template>
  <div class="components-input-demo-presuffix">
    <a-row style="height: 700px">
      <BasicTable @register="registerTable" @edit-end="handleEditEnd">
        <template #form-scanbox>
          <a-input
            v-model:value="boxCode"
            placeholder="输入/扫描容器条码"
            allowClear
            @keyup.enter="scanboxCodeNo"
            style="width: 180px"
          >
            <template #prefix>
              <scan-outlined />
            </template> </a-input
        ></template>
        <template #form-custom>
          <a-input
            v-model:value="goodsCodeNo"
            placeholder="输入/扫描物料条码"
            allowClear
            @keyup.enter="scangoodsCodeNo"
            style="width: 180px"
          >
            <template #prefix>
              <scan-outlined />
            </template> </a-input
        ></template>
        <template #form-remoteSearch>
          <a-input
            v-model:value="goodsCodeNo"
            placeholder="批次号"
            allowClear
            @keyup.enter="selectGoods"
            style="width: 180px"
          >
            <template #prefix>
              <scan-outlined />
            </template> </a-input
        >
          <!-- <ApiSelect
            :api="optionsListApi"
            showSearch
            allowClear
            v-model:value="selectGoods"
            :filterOption="false"
            resultField="list"
            :params="searchParams"
            @search="onSearch"
            @select="onSelect"
          /> -->
        </template>
        <template #expandedRowRender="{ index }">
          <a-table :columns="innerColumns" :data-source="innerData[index]" :pagination="false" />
          <!-- <span>No: {{ index }} </span> -->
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

    <a-row style="margin:10px">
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
        @click="createOut"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('创建出库任务') }}
      </a-button>
      <a-button
        @click="reset"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('重置') }}
      </a-button>
    </a-row>
    <!-- </a-tab-pane>
      <a-tab-pane key="2" :tab="tabName2" force-render>
        <a-row style="height: 550px">
          <BasicTable @register="registerFinishTable" size="small">
            <template #action="{ record }">
              <TableAction
                :actions="[
                  {
                    icon: 'ant-design:delete-outlined',
                    //label: t('common.delText'),
                    onClick: handleDeleteFinishTable.bind(null, record),
                  },
                ]"
              />
            </template>
          </BasicTable>
        </a-row>
      </a-tab-pane>
    </a-tabs> -->
  </div>
</template>
<script lang="ts">
  import { computed, reactive, Ref, unref, UnwrapRef } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { defineComponent, ref } from 'vue';
  import { ScanOutlined } from '@ant-design/icons-vue';
  import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
  import { useGlobSetting } from '/@/hooks/setting';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { useDesign } from '/@/hooks/web/useDesign';
  import { useLocaleStore } from '/@/store/modules/locale';
  import { ApiSelect } from '/@/components/Form';
  import { router } from '/@/router';
  import moment from 'moment';
  import {
    tableColumns,
    searchFormSchema,
    // getCustomTableListAsync,
    getGoodsByCodeAsync,
    DataItem,
    getSelectOptionsAsync,
    createPickOut,
    pickAssign,
  } from './PickOut';
  import {
    PagingGoodsListInput,
    BindGoodssInput,
    GoodsInBox,
    CreateBindBoxStockTaskDto,
    PickAssignDto,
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
      let goodsCodeNo = ref<string>('');
      let activeKey = ref<string>('1');
      let tabName2 = ref<string>('已上架(0)');
      let selectGoods = ref<string>('');
      // let tableDataSource = ref<DataItem[]>([]);
      let tableDataSource = reactive<DataItem[]>([]);
      let myExpandedRowKeys = ref<string[]>([]);
        let Scell = ref<string>('');
      const innerColumns = [
        { title: '容器条码', dataIndex: 'boxCode' },
        { title: '库位号', dataIndex: 'cellCode' },
        { title: '批号', dataIndex: 'goodsBatchNo' },
        {
          title: '入库日期',
          dataIndex: 'creationTime',
          customRender: ({ text }) => {
            return moment(text).format('YYYY-MM-DD HH:mm:ss');
          },
        },
        { title: '数量', dataIndex: 'quantity' },
        {
          title: 'Action',
          dataIndex: 'operation',
          key: 'operation',
        },
      ];
      let innerData = reactive<PickAssignDto[][]>([]);

      const keyword = ref<string>('');
      const searchParams = computed<Recordable>(() => {
        return { keyword: unref(keyword) };
      });
      function onSearch(value: string) {
        keyword.value = value;
      }
      async function onSelect(value, option: any) {
        goodsCodeNo.value = '';
        console.log(value);
        console.log(option);
        console.log(selectGoods.value);
        if (value === '') {
          return;
        }
        // reload();
        addGoods2(value);
        // return (await addGoods(value))?.items;
      }
      // table配置
      const [registerTable, { reload, getRawDataSource, getDataSource, setTableData }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
          resetFunc: reset,
          // submitFunc: mysubmit,
        },
        // api: getCustomTableList,
        dataSource: tableDataSource,
        showTableSetting: false,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        rowKey: 'goodsCode', //设置选择项的key
        // rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 450,
        // expandRowByClick: true,
        onExpand: myExpand,
        // onExpandedRowsChange: myExpandChange,
        // expandedRowKeys: myExpandedRowKeys,
        actionColumn: {
          width: 80,
          title: t('common.action'),
          dataIndex: 'action',
          slots: {
            customRender: 'action',
          },
          fixed: 'right',
        },
      });

      // function mysubmit() {
      //   selectGoods.value = '';
      //   reload();

      //   // alert(1);
      // }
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
      // function myExpandChange(expandedRows) {
      //   console.log(expandedRows);
      //   // myExpandedRowKeys.value = [];
      // }
      function myExpand(expanded, record) {
        console.log(expanded, record);
        // myExpandedRowKeys.value = [];
      }

      // async function getPageDetaiTableListAsync(params) {
      //   if (boxCode.value == '') {
      //     return [];
      //   }
      //   params.storageBoxCode = boxCode.value;
      //   return await getTableListAsync(params);
      // }

      /**
       * 创建组盘入库
       */
      async function createOut() {
        if (Scell.value == '') {
          message.warn(t('出库库位为空'));
          return;
        }
        console.log(innerData);
        let params: PickAssignDto[] = new Array<PickAssignDto>();
        for (let index = 0; index < innerData.length; index++) {
          for (let y = 0; y < innerData[index].length; y++) {
            params.push(innerData[index][y]);
          }
        }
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

      /**
       * 扫描物料条码，增加组盘物料
       */
      async function scangoodsCodeNo() {
        console.log(goodsCodeNo.value);
        // alert(goodsCodeNo.value);

        if (goodsCodeNo.value !== '') {
          return await addGoods2(goodsCodeNo.value);
        }
        // reload();
      }

      async function scanboxCodeNo() {
        console.log(goodsCodeNo.value);
        // alert(goodsCodeNo.value);

        if (goodsCodeNo.value !== '') {
          return await addGoods2(goodsCodeNo.value);
        }
        // reload();
      }

      async function addGoods2(goodsCode: string) {
        let params: PagingGoodsListInput = new PagingGoodsListInput();
        params.goodsCode = goodsCode;
        // let findGoods = (await getGoodsByCodeAsync(params)) as unknown as DataItem;
        let findGoods = await getGoodsByCodeAsync(params);
        console.log(findGoods);
        if (findGoods == undefined) {
          message.warn(t('未查询到的该物料'));
          return;
        }
        if (tableDataSource.filter((f) => f.goodsId == findGoods.id).length > 0) {
          message.warn(t('扫码物料已组盘'));
          return;
        }
        // let goodsItemDataList: DataItem[] = tableDataSource.value;
        let goodsItemDataList: DataItem[] = tableDataSource;
        let goodsItemData: DataItem = new DataItem();
        goodsItemData.goodsId = findGoods.id;
        goodsItemData.goodsCode = findGoods.goodsCode;
        goodsItemData.goodsName = findGoods.goodsName;
        goodsItemData.goodsSpec = findGoods.goodsSpec;
        goodsItemData.goodsBand = findGoods.goodsConstProperty1;
        goodsItemData.goodsUnits = findGoods.goodsUnits;
        goodsItemData.quantity = 0;
        goodsItemData.availableQty = 0;
        goodsItemDataList.push(goodsItemData);
        let interDataItem: PickAssignDto[] = [];
        innerData.push(interDataItem);
        setTableData(goodsItemDataList);
        // tableDataSource.value = goodsItemDataList;
        console.log(getDataSource<any>());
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
        scangoodsCodeNo,
        scanboxCodeNo,
        searchParams,
        onSearch,
        onSelect,
        optionsListApi,
        selectGoods,
        handleEditEnd,
        tableDataSource,
        innerColumns,
        innerData,
        myExpandedRowKeys,
      };
    },
  });
</script>
