<template>
  <div class="components-input-demo-presuffix">
    <a-row style="height: 700px">
      <BasicTable
        @register="registerTable"
        @edit-end="handleEditEnd"
        @edit-change="handleEditChange"
      >
        <template #form-scanbill>
          <a-input
            v-model:value="billCode"
            placeholder="输入入库单号"
            allowClear
            @keyup.enter="scanBillCode"
            style="width: 180px"
          >
            <template #prefix>
              <scan-outlined />
            </template> </a-input
        ></template>
        <template #form-scanbox>
          <a-input
            v-model:value="boxCode"
            placeholder="扫描容器"
            allowClear
            @keyup.enter="scanBoxCode"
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
          <ApiSelect
            :api="optionsListApi"
            showSearch
            allowClear
            v-model:value="selectGoods"
            :filterOption="false"
            resultField="list"
            :params="searchParams"
            @search="onSearch"
            @select="onSelect"
          />
        </template>
        <template #toolbar>
          <a-button
            preIcon="ant-design:plus-circle-outlined"
            type="primary"
            @click="openImportBillInModal"
            v-auth="'WarehouseManagement.GoodsManagement.Create'"
          >
            {{ t('EXCEL导入') }}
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
    <a-row style="margin:10px">
      
      <a-input
            v-model:value="Scell"
            placeholder="设置入库库位"
            allowClear
            
            style="width: 180px"
          >
          </a-input>
    </a-row>
    <a-row>
      <a-button
        @click="bindBox"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('组盘') }}
      </a-button>
      <a-button
        @click="createIn"
        preIcon="ant-design:plus-circle-outlined"
        type="primary"
        style="margin-left: 10px"
      >
        {{ t('组盘入库') }}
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
    <ImportBillIn
      @register="registerImportBillInModal"
      @reload="excelImport"
      :bodyStyle="{ 'padding-top': '0' }"
    />
  </div>
</template>
<script lang="ts">
  import { computed, reactive, Ref, unref, UnwrapRef } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { defineComponent, ref } from 'vue';
  import { useModal } from '/@/components/Modal';
  import { ScanOutlined } from '@ant-design/icons-vue';
  import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { ApiSelect } from '/@/components/Form';
  import ImportBillIn from './BillInExcel.vue';
  import {
    tableColumns,
    searchFormSchema,
    // getCustomTableListAsync,
    getGoodsByCodeAsync,
    getSelectOptionsAsync,
    pageBoxDetailsByCode,
    bindGoodss,
    createBindBoxIn,
    DataItem,
    getMatListByScanOrderNo
  } from './BillBindBox';
  import {
    PagingGoodsListInput,
    PagingStorageBoxDetailByCodeInput,
    BindGoodssInput,
    GoodsInBox,
    CreateStorageBoxDto,
    CreateBindBoxStockTaskDto,
  } from '/@/services/ServiceProxies';
  import { useUserStore } from '/@/store/modules/user';
  import { message } from 'ant-design-vue';
  export default defineComponent({
    name: 'BillBindBox',
    components: {
      ScanOutlined,
      BasicTable,
      TableAction,
      ApiSelect,
      ImportBillIn,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const [registerImportBillInModal, { openModal: openImportBillInModal }] = useModal();
      const userStore = useUserStore();
      let boxCode = ref<string>('');
      let billCode = ref<string>('');
      let tempBoxCode = '';
      let Scell = ref<string>('');
      let goodsCodeNo = ref<string>('');
      let activeKey = ref<string>('1');
      let tabName2 = ref<string>('已上架(0)');
      let selectGoods = ref<string>('');
      const test = () => {
        alert(1);
      };
      // let tableDataSource = ref<DataItem[]>([]);
      let tableDataSource = reactive<DataItem[]>([]);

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
          //resetFunc: getMatListByScanOrderNo,
          // submitFunc: mysubmit,
        },
        // api: getCustomTableList,
        dataSource: tableDataSource,
        showTableSetting: false,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        //rowKey: 'index', //设置选择项的key
        // rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 450,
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
      const handleDelete = (record: Recordable) => {
        // let data = getDataSource<any>();
        // console.log(record);
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            // await deleteShelfAsync({ id: record.id, reload });
            // let aaa = data as DataItem[];
            let selectIndex = tableDataSource.findIndex((f) => f.goodsCode == record.goodsCode);
            tableDataSource.splice(selectIndex, 1);
            // console.log(aaa);
            // tableDataSource = goodsItemDataList;
            setTableData(tableDataSource);
            // deleteSelectRowByKey('12');
          },
        });
      };
      function handleEditEnd({ record, index, key, value }: Recordable) {
        console.log(record, index, key, value);
        // tableDataSource.value.splice(index, 1, record);
        tableDataSource.splice(index, 1, record);
        // tableDataSource.value.splice(index, 1, record);
        console.log('aaa', tableDataSource);
        return false;
      }

      function handleEditChange({ column, value, record }: Recordable) {
        // tableDataSource.findIndex((x) => x.goodsId == record.goodsId);
        // console.log(tableDataSource.findIndex((x) => x.goodsId == record.goodsId));
        console.log(column, value, record);
        if (column.dataIndex === 'goodsBatchNo') {
          record.goodsBatchNo = value;
        }
        if (column.dataIndex === 'quantity') {
          record.quantity = value;
        }
        // record.goodsBatchNo
        tableDataSource.splice(
          tableDataSource.findIndex((x) => x.goodsId == record.goodsId),
          1,
          record
        );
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
        let keyArr: string[] = params.keyword.toString().split('&');
        if (keyArr.length > 0) {
          inputParams.goodsSpec = keyArr[1];
        }
        inputParams.goodsName = keyArr[0];
        console.log(keyArr, inputParams);
        return (await getSelectOptionsAsync(inputParams)) as DemoOptionsItem[];
        // return [
        //   {
        //     label: 'All',
        //     value: 'All',
        //   } as DemoOptionsItem,
        //   {
        //     label: 'Cancel',
        //     value: 'Cancel',
        //   } as DemoOptionsItem,
        //   {
        //     label: 'Executing',
        //     value: 'Executing',
        //   } as DemoOptionsItem,
        //   {
        //     label: 'Complete',
        //     value: 'Complete',
        //     // key: 2,
        //   } as DemoOptionsItem,
        // ];
      }

      // async function getPageDetaiTableListAsync(params) {
      //   if (boxCode.value == '') {
      //     return [];
      //   }
      //   params.storageBoxCode = boxCode.value;
      //   return await getTableListAsync(params);
      // }
      /**
       * 组盘
       */
      async function bindBox() {
        if (boxCode.value == '') {
          message.warn(t('容器条码为空'));
          return;
        }
        let tableGoodSDatas = (await getDataSource<any>()) as DataItem[];
        if (tableGoodSDatas == undefined) {
          message.warn(t('组盘数据为空'));
          return;
        }
        console.log(tableGoodSDatas);
        let bindBoxData: BindGoodssInput = new BindGoodssInput();
        bindBoxData.storageBoxBarCode = boxCode.value;
        bindBoxData.goodsList = new Array<GoodsInBox>();
        // for (let index = 0; index < tableGoodSDatas.length; index++) {
        //   let DataItem-new
        //   tableDatas[index].storageBoxBarCode = boxCode.value;
        // }
        // let tableGoodSItems = tableGoodSDatas.items as DataItem[];
        for (let index = 0; index < tableGoodSDatas.length; index++) {
          let DataItem: GoodsInBox = new GoodsInBox();
          DataItem.goodsId = tableGoodSDatas[index].goodsId as number;
          DataItem.quantity = tableGoodSDatas[index].quantity as number;
          DataItem.goodsBatchNo = tableGoodSDatas[index].goodsBatchNo as string;
          DataItem.planListId = tableGoodSDatas[index].planListId as number;
          bindBoxData.goodsList.push(DataItem);
        }

        console.log(bindBoxData);
        await bindGoodss(bindBoxData).then(() => {
          message.success(t('组盘成功'));
        });
      }

      /**
       * 创建组盘入库
       */
      async function createIn() {
        if (boxCode.value == '') {
          message.warn(t('容器条码为空'));
          return;
        }
        if (Scell.value == '') {
          message.warn(t('入库库位为空'));
          return;
        }
        let tableGoodSDatas = (await getDataSource<any>()) as DataItem[];
        if (tableGoodSDatas == undefined) {
          message.warn(t('组盘数据为空'));
          return;
        }
        console.log(tableGoodSDatas);
        let bindBoxData: CreateBindBoxStockTaskDto = new CreateBindBoxStockTaskDto();
        bindBoxData.stockBarcode = boxCode.value;
        //bindBoxData.goodsList = new Array<GoodsInBox>();
        bindBoxData.manageTypeCode = 'CTUNPFullStockIn';
        bindBoxData.startCellCode = Scell.value; //入库口暂时默认
        // for (let index = 0; index < tableGoodSDatas.length; index++) {
        //   let DataItem-new
        //   tableDatas[index].storageBoxBarCode = boxCode.value;
        // }
        // let tableGoodSItems = tableGoodSDatas.items as DataItem[];
        // for (let index = 0; index < tableGoodSDatas.length; index++) {
        //   let DataItem: GoodsInBox = new GoodsInBox();
        //   DataItem.goodsId = tableGoodSDatas[index].goodsId as number;
        //   DataItem.quantity = tableGoodSDatas[index].quantity as number;
        //   DataItem.goodsBatchNo = tableGoodSDatas[index].goodsBatchNo as string;
        //   bindBoxData.goodsList.push(DataItem);
        // }

        console.log(bindBoxData);
        await createBindBoxIn(bindBoxData).then(() => {
          message.success(t('创建组盘入库成功'));
        });
      }

      function reset() {
        boxCode.value = '';
        goodsCodeNo.value = '';
        selectGoods.value = '';
        tempBoxCode = '';
        // tableDataSource.value = [];
        // tableDataSource = [];
        // setTableData([]);
        //tableDataSource = [];
        tableDataSource.splice(0, tableDataSource.length);
        //setTableData(tableDataSource);
        setTableData(tableDataSource)
      }

      /**
       * 扫描容器条码
       */
      async function scanBoxCode() {
        // reload();
        //console.log("1")
        if (boxCode.value !== '') {
          if (boxCode.value !== tempBoxCode) {
            let boxparams: CreateStorageBoxDto =
              new CreateStorageBoxDto();
            boxparams.storageBoxBarcode = boxCode.value;
            //console.log('##', tempBoxCode);
            tempBoxCode = boxCode.value;
            await pageBoxDetailsByCode(boxparams).then((result)=>{
              
              result?.forEach((element) => {
              let goodsItemData: DataItem = new DataItem();
              goodsItemData.goodsId = element.goodsId;
              goodsItemData.goodsCode = element.goodsCode;
              goodsItemData.goodsName = element.goodsName;
              goodsItemData.goodsSpec = element.goodsSpec;
              goodsItemData.quantity = element.quantity;
              goodsItemData.planListId = element.planListId;
              //goodsItemData.goodsBand = element.goodsBand;
              goodsItemData.goodsUnits = element.goodsUnits;
              goodsItemData.goodsBatchNo = element.goodsBatchNo;
              tableDataSource.push(goodsItemData);
            })
            setTableData(tableDataSource);
            }).catch(()=>{
              message.error('错误')
            })

          }
        }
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

      async function getCustomTableList(params) {
        if (boxCode.value !== '') {
          if (boxCode.value !== tempBoxCode) {
            let boxparams: PagingStorageBoxDetailByCodeInput =
              new PagingStorageBoxDetailByCodeInput();
            boxparams.storageBoxCode = boxCode.value;
            console.log('##', tempBoxCode);
            tempBoxCode = boxCode.value;
            return await pageBoxDetailsByCode(boxparams);
          }
        }
        if (goodsCodeNo.value !== '') {
          return await addGoods(goodsCodeNo.value);
        }
        if (selectGoods.value !== '') {
          return await addGoods(selectGoods.value);
        }
        return await getRawDataSource<any>();
      }
      async function addGoods(goodsCode: string) {
        // let params: PagingGoodsListInput = new PagingGoodsListInput();
        // params.goodsCode = goodsCode;
        // let findGoods = (await getGoodsByCodeAsync(params)) as unknown as DataItem;
        let findGoods = await getGoodsByCodeAsync(goodsCode)[0];
        // console.log(findGoods);
        if (findGoods == undefined) {
          message.warn(t('未查询到的该物料'));
          return;
        }
        let goodsItemData: DataItem = new DataItem();
        goodsItemData.goodsId = findGoods.id;
        goodsItemData.goodsCode = findGoods.goodsCode;
        goodsItemData.goodsName = findGoods.goodsName;
        goodsItemData.goodsSpec = findGoods.goodsSpec;
        goodsItemData.planListId = findGoods.planListId;
        goodsItemData.goodsBand = findGoods.goodsConstProperty1;
        goodsItemData.goodsUnits = findGoods.goodsUnits;
        let tableTotalData = await getRawDataSource<any>();
        // console.log(tableTotalData);
        if (tableTotalData.items === undefined) {
          let goodsItems: DataItem[] = [];
          goodsItemData.quantity = 1;
          goodsItems.push(goodsItemData);
          return {
            items: goodsItems,
            totalCount: 1,
          };
        } else {
          let goodsItems: DataItem[] = tableTotalData.items as DataItem[];
          console.log('@@@', goodsItems);
          if (goodsItems.filter((f) => f.goodsCode == goodsItemData.goodsCode).length > 0) {
            message.warn(t('容器中已存在该物料'));
            return {
              items: goodsItems,
              totalCount: goodsItems.length,
            };
          }
          goodsItemData.quantity = 1;
          goodsItems.push(goodsItemData);
          return {
            items: goodsItems,
            totalCount: goodsItems.length,
          };
          // tabName2.value = '已上架(' + finishTableData.totalCount + ')';
        }
      }

      async function addGoods2(goodsCode: string) {
        let findGoods:GoodsInBox[] = [];
            await getGoodsByCodeAsync(goodsCode).then((res)=>{
              findGoods = res
            });
            if (findGoods == undefined) {
            message.warn('未查询到的该物料');
            return;
            }
            let goodsItemData: DataItem = new DataItem();
            goodsItemData.goodsId = findGoods[0].goodsId;
            goodsItemData.goodsCode = findGoods[0].goodsCode;
            goodsItemData.goodsName = findGoods[0].goodsName;
            goodsItemData.goodsSpec = findGoods[0].goodsSpec;
            goodsItemData.planListId = findGoods[0].planListId;
            goodsItemData.goodsBatchNo = findGoods[0].goodsBatchNo;
            goodsItemData.goodsUnits = findGoods[0].goodsUnits;
            goodsItemData.quantity = 1;
            tableDataSource.push(goodsItemData);
            setTableData(tableDataSource)
      }

      async function excelImport(val) {
        let importData = val as DataItem[];
        for (let index = 0; index < importData.length; index++) {
          const element = importData[index];
          let params: PagingGoodsListInput = new PagingGoodsListInput();
          params.goodsCode = element.goodsCode;
          let findGoods = await getGoodsByCodeAsync(params);
          console.log(findGoods);
          if (findGoods == undefined) {
            message.warn(t('未查询到的该料号：' + element.goodsCode));
            importData.splice(index, 1);
            // return;
          } else {
            importData[index].goodsId = findGoods.id;
          }
        }


       
        await setTableData(importData);
        // alert(val.value);
      }

      async function scanBillCode() {
        if(billCode.value == ''){
          message.warn('请先输入单据')
          return
        }
         await getMatListByScanOrderNo(billCode.value).then((result)=>{
          //tableDataSource.push(result[0])
          
            result?.forEach((element) => {
              let goodsItemData: DataItem = new DataItem();
              goodsItemData.goodsId = element.goodsId;
              goodsItemData.goodsCode = element.goodsCode;
              goodsItemData.goodsName = element.goodsName;
              goodsItemData.goodsSpec = element.goodsSpec;
              goodsItemData.quantity = element.quantity;
              //goodsItemData.goodsBand = element.goodsBand;
              goodsItemData.planListId = element.planListId;
              goodsItemData.goodsUnits = element.goodsUnits;
              goodsItemData.goodsBatchNo = element.goodsBatchNo;
              tableDataSource.push(goodsItemData);
            });
            setTableData(tableDataSource)
          //console.log(tableDataSource)
         })
      }

      return {
        test,
        registerTable,
        t,
        scanBillCode,
        handleDelete,
        reload,
        boxCode,
        billCode,
        goodsCodeNo,
        activeKey,
        tabName2,
        bindBox,
        createIn,
        reset,
        scanBoxCode,
        scangoodsCodeNo,
        searchParams,
        onSearch,
        onSelect,
        optionsListApi,
        selectGoods,
        handleEditEnd,
        handleEditChange,
        tableDataSource,
        registerImportBillInModal,
        openImportBillInModal,
        excelImport,
        Scell,
      };
    },
  });
</script>
