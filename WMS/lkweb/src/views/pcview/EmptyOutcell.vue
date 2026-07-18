<template>
    <div class="components-input-demo-presuffix">
      <div class="components-page-header-demo-content">
      <a-page-header
        class="site-page-header"
        style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/material/rcl')"
      >
      <template #title>
        <h1 @click="rcl">补充空容器</h1>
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
   

    <a-row>
        <a-col :span="4" :offset="5">
            <div class="htext">
                <h1 >当前库位:</h1>
            </div>
        </a-col>
        <a-col :span="8">
            <a-input
                v-model:value="scell"
                placeholder="扫描当前库位"
                ref="CellInput"  :allowClear="true"  @keyup.enter="scanPlanCode" @focus="focusFn" class="myinput_daer"
            >
                <template #prefix>
                    <scan-outlined />
                </template>
         
            </a-input>
            
            <a-input v-model:value="errormsg" disabled="false" placeholder="提示信息" class="myinput_daer"/>
        </a-col>
    </a-row>
    
    

    
      <div style="height: 120px;">
  
      </div>
      <div class="tab-barPC">
      
            <!-- <a-button @click="bindBox"  type="primary" class="tab-barPC">
              补充空容器
            </a-button> -->
            <a-button @click="reset"  type="primary" class="btn_PC">
              重置
            </a-button>
            <a-button @click="createIn" :disabled="isLock"  type="primary" class="btn_PC">
                补充空容器
            </a-button>     
          
      </div> 
    </div>
    
    <!-- <BoxBindShelf v-model:visible="bindModalShow" :storageBoxBarcode="storageBoxBarcode" ></BoxBindShelf> -->
  </template>
  
  <script lang="ts">
    import { defineComponent, ref ,computed,onMounted, reactive ,} from 'vue';
    import {  ScanOutlined } from '@ant-design/icons-vue';
    import { message } from 'ant-design-vue';
    import { CloseCircleOutlined,TableOutlined } from '@ant-design/icons-vue';
    import {
    DataItem,
    createCTUOut,
    getTableListAsync2
    } from './EmptyOutCell';
    import { router } from '/@/router';
    import {
      CreateStockTaskDto,PagingStorageBoxListInput
    } from '/@/services/ServiceProxies';
    import { BasicTable,  TableAction, } from '/@/components/Table';
    
  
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
        let scell = ref<string>('')
        let good = ref<string>('')
        let planCode = ref<string>('')
        let storageBoxBarcode = ref<string>('')
        let tableDataSource = reactive<DataItem[]>([]);
        let empty : number = 0;
        let errormsg = ref<string>('')
        let isLock = ref(false)
      function reset(){
        scell.value = '';
        planCode.value = '';
        good.value = '';
        storageBoxBarcode.value = '';
        tableDataSource.length = 0;
        errormsg.value = '提示信息'
      }

        //扫描库位获取空容器
        async function scanPlanCode(){
            if(scell.value == ''){
            errormsg.value = '请扫描当前库位'
            return
            }
            errormsg.value = '扫码成功'
            empty = 0;
            let params = new PagingStorageBoxListInput()
            await getTableListAsync2(params).then((result)=>{
                if(result.items?.length == 0 || result.items == null){
                    errormsg.value = '当前没有空容器'
                }else{
                    empty = result.items[0].id
                }
                
         })
        }





      async function createIn() {
        if (scell.value == '') {
          errormsg.value = '当前库位为空'
          return;
        }
        if (empty == 0 ) {
          errormsg.value = '没有空容器'
          return;
        }


        let bindBoxData: CreateStockTaskDto = new CreateStockTaskDto();
        bindBoxData.storageBoxId = empty;
        bindBoxData.manageTypeCode = 'CTUStockOut';
        bindBoxData.endCellCode = scell.value; 
        isLock.value = true
        await createCTUOut(bindBoxData).then(() => {
          errormsg.value = '创建空容器出库成功'
        }).catch((response)=>{
          errormsg.value = response.error.message
        });

        setTimeout(()=>{
              isLock.value = false
            },2000)
      }

      //获取焦点
        const CellInput =ref()

        function focusFn(e){
         e.target.setAttribute('readonly', 'readonly');
          setTimeout(() => {
            e.target.removeAttribute('readonly');
          }, 200);            
        }
        const rcl = async () => {
        await router.replace('/material/rcl');
      };
          
        return {
            rcl,
            scell,
            good,
            planCode,
            storageBoxBarcode,
            tableDataSource,
            reset,
            createIn,
            scanPlanCode,
            CellInput,
            isLock,
            focusFn,
            errormsg,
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
  