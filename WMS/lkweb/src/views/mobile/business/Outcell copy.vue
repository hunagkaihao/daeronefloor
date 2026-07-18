<template>
    <div class="components-input-demo-presuffix">
      <div class="components-page-header-demo-content">
      <a-page-header
        title="物料出库"
        class="site-page-header"
        style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/mobilehome')"
      >
      <template #extra> 
          <a-space style="line-height: 32px;" >
  
            
            <a-dropdown >
              <a class="ant-dropdown-link" @click.prevent>
                <!-- {{getUserInfo.realName}}               -->
              </a>
              <template #overlay>
                <a-menu>
                  <a-menu-item >
                    <a @click="">退出</a>
                  </a-menu-item>
                  
                </a-menu>
              </template>
            </a-dropdown>
            
          </a-space>

                 
        </template>
        
      </a-page-header>
    </div>
    <a-row>
      <a-col :span="5">
          <div class="htext">
              <h1 >目标库位:</h1>
          </div>
      </a-col>
      <a-col :span="18">
          <a-input
              v-model:value="scell"
              placeholder="扫描目标储位"
              ref="Ref2"
                  :allowClear="true"
          >
              <template #prefix>
                  <scan-outlined />
              </template>

          </a-input>
      </a-col>
  </a-row>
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
       
      </BasicTable>

    </div>
    <!-- <BoxBindShelf v-model:visible="bindModalShow" :storageBoxBarcode="storageBoxBarcode" ></BoxBindShelf> -->
  </template>
  
  <script lang="ts">
    import { defineComponent, ref ,computed,onMounted, reactive} from 'vue';
    import {  ScanOutlined } from '@ant-design/icons-vue';
    import { message } from 'ant-design-vue';
    import { CloseCircleOutlined,TableOutlined } from '@ant-design/icons-vue';
    import { useMessage } from '/@/hooks/web/useMessage';
    import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
    import { useI18n } from '/@/hooks/web/useI18n';

    import {
        tableColumns,
        searchFormSchema,
        DataItem,
        getSelectOptionsAsync,
        createGoodsOut,
        pickAssign,
        getCustomTableList,
      } from './outCell';
    import {
      PagingGoodsListInput,
      PickAssignDto,
      StorageBoxDetailDto,
      GoodsOutDto,
      } from '/@/services/ServiceProxies';
  
    export default defineComponent({
      name: 'OutCella',
      components: {
        ScanOutlined,
        BasicTable,
        TableAction,
        CloseCircleOutlined,
        TableOutlined,
      },
      setup() {
        let tableDataSource = reactive<DataItem[]>([]);
        let scell = ref<string>('')

      const { createConfirm } = useMessage();
      const { t } = useI18n();
      let goodsCodeNo = ref<string>('');

      let selectGoods = ref<string>('');
      // let tableDataSource = ref<DataItem[]>([]);
      let myExpandedRowKeys = ref<string[]>([]);

      let innerData = reactive<PickAssignDto[][]>([]);

      const keyword = ref<string>('');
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
        },
        api: customGetTableListAsync,
        //dataSource: tableDataSource,
        showTableSetting: false,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: false,
        rowKey: 'id', //设置选择项的key
        rowSelection: { type: 'radio' }, // 可尝试其它设置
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
       * 创建物料出库
       */

      async function createOut() {
        let b = getSelectRows() as StorageBoxDetailDto[]
         if (scell.value == '') {
           message.warn(t('出库库位为空'));
           return;
         }
        if(b.length == 0){
          message.warn(t('请先选择物料'));
          return;
        }
        let params: GoodsOutDto = new GoodsOutDto();
        for (let index = 0; index < b.length; index++) {
          params.boxCode = b[index].storageBoxBarcode
          params.goodsId = b[index].goodsId
          params.storageBoxId = b[index].storageBoxId
          params.storageDetailId = b[index].id
          params.quantity = b[index].quantity
          params.goodsProperty1 = b[index].goodsProperty1   
        }
        params.endCode = scell.value

        await createGoodsOut(params).then(() => {
          message.success(t('创建物料出库成功'));
        }).catch((respose)=>{
          message.error(respose.error.message)
        });
        clearSelectedRowKeys();
      }

      function reset() {
        goodsCodeNo.value = '';
        selectGoods.value = '';
        for (let index = 0; index < innerData.length; index++) {
          innerData[index] = [];
        }
        tableDataSource.splice(0, tableDataSource.length);
        setTableData(tableDataSource);

      }

        

          
        return {

        scell,
        registerTable,
        t,
        handleDelete,
        reload,
        goodsCodeNo,
        createOut,
        reset,
        onSearch,
        optionsListApi,
        selectGoods,
        handleEditEnd,
        tableDataSource,
        innerData,
        myExpandedRowKeys,
        getSelectRows,

        };
      },
    });
  </script>
  <style scoped>
    
    .btn_4{     
      /* margin-left: 9px; */
      margin: auto;
      margin-top: 10px;
      margin-bottom: 10px;
    }
    .htext{
      text-align: center;
      line-height: 30px;
    }
    
    .tab-bar {
      display: flex;
      position: fixed;
      position: fixed;
      left: 0;
      right: 10px;
      bottom: 0;
      height: 49px;
      background-color: #fff;
    }
    .tab-bar-item {
      flex: 1;
      text-align: center;
    }
  
  </style>
  