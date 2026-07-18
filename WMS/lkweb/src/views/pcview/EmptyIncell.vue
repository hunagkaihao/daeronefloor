<template>
    <div class="components-input-demo-presuffix">
      <div class="components-page-header-demo-content">
      <a-page-header
        class="site-page-header"
        style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/material/jzm')"
      >
      <template #title >
        <h1 @click="jzm">空容器入库</h1>
      </template>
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
    <a-row >
      <a-col :span="4" :offset="5">
        <div class="htext">
        <h1>容器条码:</h1>
        </div>
      </a-col>
      <a-col :span="8">
        <a-input v-model:value="storageBoxBarcode" placeholder="扫描容器" ref="Ref" :allowClear="true"  @keyup.enter="scanStorageBoxBarcode" @focus="focusFn" class="myinput_daer">
        <template #prefix>
          <scan-outlined />
        </template>
        </a-input>
        <a-input v-model:value="errormsg" disabled="false" placeholder="提示信息" />
      </a-col>
    </a-row>
  
    <br>

    <a-row>
        <a-col :span="4" :offset="5">
            <div class="htext">
                <h1 >当前库位:</h1>
            </div>
        </a-col>
        <a-col :span="8" >
            <a-input
            class="myinput_daer"
                v-model:value="scell"
                placeholder="扫描当前库位"
                    :allowClear="true"
                    @focus="focusFn" 
            >
                <template #prefix>
                    <scan-outlined />
                </template>
            </a-input>
            <a-input v-model:value="errormsg2" disabled="false" placeholder="提示信息" />
        </a-col>
    </a-row>
    


  

  
    
    
      <div style="height: 140px;">
  
      </div>
      <div class="tab-barPC">
      

            <a-button @click="reset"  type="primary" class="btn_PC">
              重置
            </a-button>
            <a-button @click="createIn"  type="primary" class="btn_PC">
              入库
            </a-button>     
          
      </div> 
    </div>

</template>
  
  <script lang="ts">
    import { defineComponent, ref,computed, onMounted, reactive} from 'vue';
    import {  ScanOutlined,TableOutlined } from '@ant-design/icons-vue';
    import { CloseCircleOutlined } from '@ant-design/icons-vue';
    import { message } from 'ant-design-vue';
    import {
    pageBoxDetailsByCode,
    bindGoodss,
    getTableListAsync2,
    createCTUIn,
    DataItem,
  } from './Incell';
    import { router } from '/@/router';
    import {
        CreateStorageBoxDto,GoodsInBox,BindGoodssInput,CreateStockTaskDto,PagingGoodsListInput
    } from '/@/services/ServiceProxies';
    import { BasicTable,  TableAction, } from '/@/components/Table';
    
  
    export default defineComponent({
      name: 'Incell',
      components: {
        ScanOutlined,
        BasicTable,
        TableAction,
        TableOutlined,
        CloseCircleOutlined,
      },
      setup() {
        let scell = ref<string>('')
        let good = ref<string>('')
        let planCode = ref<string>('')
        let storageBoxBarcode = ref<string>('')
        let tableDataSource = reactive<DataItem[]>([]);
        let tempBoxCode = '';
        let errormsg = ref<string>('')
        let errormsg2 = ref<string>('')
        const value = ref<string | undefined>(undefined);
        const options = reactive<DataItem[]>([

      ]);

      function reset(){
        scell.value = '';
        planCode.value = '';
        good.value = '';
        storageBoxBarcode.value = '';
        tempBoxCode = '';
        tableDataSource.length = 0;
      }



        async function scanStorageBoxBarcode(){
            if (storageBoxBarcode.value !== '') {
              if (storageBoxBarcode.value == tempBoxCode) {
                return
              }
            tempBoxCode = storageBoxBarcode.value;
            let boxparams: CreateStorageBoxDto =
              new CreateStorageBoxDto();
            boxparams.storageBoxBarcode = storageBoxBarcode.value;

            await pageBoxDetailsByCode(boxparams).then((result)=>{
              
              result?.forEach((element) => {
              let goodsItemData: DataItem = new DataItem();
              goodsItemData.goodsId = element.goodsId;
              goodsItemData.goodsCode = element.goodsCode;
              goodsItemData.goodsName = element.goodsName;
              goodsItemData.goodsSpec = element.goodsSpec;
              goodsItemData.quantity = element.quantity;
              goodsItemData.goodsUnits = element.goodsConstProperty1;
              goodsItemData.goodsBatchNo = element.goodsBatchNo;
              goodsItemData.goodsProperty1 = element.goodsProperty1;
              tableDataSource.push(goodsItemData);
            })
              errormsg.value = '扫码成功'
            }).catch((response)=>{
              errormsg.value = response.error.message
            })
        }
        }

        
      async function createIn() {
        if (storageBoxBarcode.value == '') {
          errormsg.value = '容器条码为空'
          return;
        }
        if (scell.value == '') {
          errormsg2.value = '入库库位为空'
          return;
        }
        if (tableDataSource.length > 0 ) {
          errormsg.value = '容器不为空,请使用组盘入库'
          return;
        }
        let bindBoxData: CreateStockTaskDto = new CreateStockTaskDto();
        bindBoxData.stockBarcode = storageBoxBarcode.value;
        bindBoxData.manageTypeCode = 'CTUStockIn';
        bindBoxData.startCellCode = scell.value; 
        
        await createCTUIn(bindBoxData).then(() => {
          errormsg.value = '创建空容器入库成功'
          reset();
        }).catch((response)=>{
          errormsg.value = '创建任务失败:'+response.error.message
        });
      }


        function focusFn(e){
         e.target.setAttribute('readonly', 'readonly');
          setTimeout(() => {
            e.target.removeAttribute('readonly');
          }, 200);            
        }

        const jzm = async () => {
        await router.replace('/material/jzm');
      };
          
        return {
            jzm,
            scell,
            good,
            planCode,
            storageBoxBarcode,
            tableDataSource,
            reset,
            createIn,
            errormsg,
            errormsg2,
            scanStorageBoxBarcode,
            options,
            value,
            focusFn,
        };
      },
    });
  </script>
  <style lang="less" scoped>
    .myinput_daer{
      height: 50px;
      font-size: 25px;
      margin-top: 10px;
      margin-bottom: 10px;
    }

    ::v-deep .ant-input{
      font-size: 25px;
      margin-top: 10px;
    }

    .btn_PC{     
      margin: auto;
      margin-top: 10px;
      margin-bottom: 10px;
      height: 70px;
      padding: 4px 16px;
      font-size: 20px;
      border-radius: 15px;
      width: 160px;
    }

    ::v-deep .ant-page-header-heading-title{
      font-size: 25px;
      margin-top: 10px;
    }


    h1{
      font-size: 25px;
      text-align: center;
      line-height: 70px;
    }
    
    .tab-barPC {
      display: flex;
      position: fixed;
      left: 0;
      right: 10px;
      bottom: 0;
      height: 140px;
      background-color: #fff;
    }
    .tab-barPC-item {
      flex: 1;
      text-align: center;
    }
  
  </style>
  