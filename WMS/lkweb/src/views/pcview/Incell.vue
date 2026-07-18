<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
    <a-page-header
      class="site-page-header"
      style="border: 1px solid rgb(235, 237, 240)"
      @back="() => $router.replace('/material/rcl')"
    >
    <template #title>
        <h3 @click="rcl">组盘入库</h3>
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
      <a-input v-model:value="storageBoxBarcode" placeholder="扫描容器" ref="Ref" :allowClear="true"  @keyup.enter="scanStorageBoxBarcode" @focus="focusFn" class="myinput_daer" >
      <template #prefix>
        <scan-outlined />
      </template>

      </a-input>
      <a-input v-model:value="errormsg1" disabled="false" class="myinput_daer" placeholder="提示信息" />
    </a-col>
  </a-row>
  <br>
  <a-row>
      <a-col :span="4" :offset="5">
          <div class="htext">
              <h1 >物料名称:</h1>
          </div>
      </a-col>
      <a-col :span="8">
          <a-input v-model:value="QRcode" placeholder="扫描卡片二维码" ref="Ref2" :allowClear="true"  @keyup.enter="scanQRcode" @focus="focusFn" class="myinput_daer" >
          <template #prefix>
            <scan-outlined />
          </template>
          </a-input>
          <a-input v-model:value="errormsg2" disabled="false" class="myinput_daer" placeholder="提示信息" />
      </a-col>
  </a-row>
      
<br>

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
                  :allowClear="true"
                  @focus="focusFn" 
                  class="myinput_daer"
          >
              <template #prefix>
                  <scan-outlined />
              </template>

          </a-input>
      </a-col>
  </a-row>
  

        
  <!-- <BasicTable 
      @register="registerTable">
      
  </BasicTable> -->
  <a-col :span="4" :offset="5">
    <div class="htext">
      <h1 >物料详情</h1>
    </div>
  </a-col>
  <a-col :span="13" :offset="5">
  <div style="height:400px;overflow:hidden;overflow-x: hidden;
      overflow-y: scroll; ">
  <a-list item-layout="horizontal" :data-source="tableDataSource" :bordered="true">
  <!-- <template #header>
    <h1>物料详情</h1>
  </template> -->
  <template #renderItem="{ item }">
    <a-list-item>
      <a-list-item-meta
        
      >
        <template #title>
          <!-- <h1> 料号：{{item.goodsCode}}</h1> -->
          <!-- <h1> 规格：{{item.goodsSpec}}</h1> -->
          <!-- <h1> 品名：{{item.goodsName}}</h1> -->
          <!-- <br> -->
          <h2> 批号：{{item.dataCode}}</h2>
          <br>
          <h2> 供应商：{{item.supplierCode}}</h2>
          <br>
          <h2> 工序号：{{item.ProcessNo}}</h2>
          <br>
          
          <h2> 料号：{{item.goodsCode}}</h2>
          <br>
          <h2> 物料名称：{{item.goodsSpec}}</h2>
          <br>
          <!-- <div> 物料批号:<a-input v-model:value="item.goodsBatchNo" :min="0" size="small" width="10px"/></div> -->
        <!-- <div>
          数量：
          <a-input v-model:value="item.quantity"  size="small" width="10px"/> 
        </div> -->
        <a-row>
          <a-col :span="5">质量:</a-col>
          <a-col :span="10">
            <a-input v-model:value="item.quantity" size="small"   />
          </a-col>
          </a-row>
        <!-- <a-row>
          <a-col :span="5">批次号:</a-col>
          <a-col :span="10">
            <a-input v-model:value="item.goodsProperty1" size="small"  />
          </a-col>
          </a-row> -->
        </template>
        
      </a-list-item-meta>
    </a-list-item>
  </template>
</a-list>
</div>
</a-col>

<!-- </div> -->




  
    <div style="height: 49px;">

    </div>
    <div class="tab-barPC">
    
          <a-button @click="bindBox"  type="primary" class="btn_PC">
            组盘
          </a-button>
          <a-button @click="reset"  type="primary" class="btn_PC">
            重置
          </a-button>
          <a-button @click="createIn"  type="primary" class="btn_PC">
            组盘入库
          </a-button>     
        
    </div> 
  </div>
  
  <!-- <BoxBindShelf v-model:visible="bindModalShow" :storageBoxBarcode="storageBoxBarcode" ></BoxBindShelf> -->
</template>

<script lang="ts">
  import { defineComponent, ref,computed, onMounted, reactive} from 'vue';
  import {  ScanOutlined,TableOutlined } from '@ant-design/icons-vue';
  import { CloseCircleOutlined } from '@ant-design/icons-vue';
  import { message } from 'ant-design-vue';
  import {
  getGoodsByCodeAsync,
  pageBoxDetailsByCode,
  bindGoodss,
  createBindBoxIn,
  DataItem,
} from './Incell';
  import {
      CreateStorageBoxDto,GoodsInBox,BindGoodssInput,CreateBindBoxStockTaskDto
  } from '/@/services/ServiceProxies';
  import { BasicTable,  TableAction, } from '/@/components/Table';
  import { router } from '/@/router';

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
      let scell = ref<string>('91-5-1')
      let good = ref<string>('')
      let planCode = ref<string>('')
      let storageBoxBarcode = ref<string>('')
      let tableDataSource = reactive<DataItem[]>([]);
      let tempBoxCode = '';
      let errormsg1 = ref<string>('')
      let errormsg2 = ref<string>('')
      let QRcode = ref<string>('')
      const value = ref<string | undefined>(undefined);
      const options = reactive<DataItem[]>([

    ]);

    function reset(){
      //scell.value = '';
      planCode.value = '';
      good.value = '';
      storageBoxBarcode.value = '';
      tempBoxCode = '';
      tableDataSource.length = 0;
      QRcode.value ='';
      errormsg1.value ='';
      errormsg2.value ='';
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
          tableDataSource.length = 0
          await pageBoxDetailsByCode(boxparams).then((result)=>{
            
            result?.forEach((element) => {
            let goodsItemData: DataItem = new DataItem();
            goodsItemData.goodsId = element.goodsId;
            goodsItemData.goodsCode = element.goodsCode;
            goodsItemData.goodsName = element.goodsName;
            goodsItemData.goodsSpec = element.goodsSpec;
            goodsItemData.quantity = element.quantity;
            //goodsItemData.planListId = element.planListId;
            goodsItemData.goodsUnits = element.goodsConstProperty1;
            goodsItemData.goodsBatchNo = element.goodsBatchNo;
            goodsItemData.goodsProperty1 = element.goodsProperty1;
            goodsItemData.dataCode = element.goodsProperty1;
            tableDataSource.push(goodsItemData);
          })
          errormsg1.value = "扫码成功"
          
          Ref2.value.focus()
          }).catch((response)=>{
          errormsg1.value = response.error.message
      });
      }
      }

      async function bindBox() {
      if (storageBoxBarcode.value == '') {
        errormsg1.value = '容器条码为空'
        return;
      }
      //let tableGoodSDatas = (await getDataSource<any>()) as DataItem[];
      if (tableDataSource == undefined) {
        errormsg2.value = '物料数据为空'
        return;
      }

      let bindBoxData: BindGoodssInput = new BindGoodssInput();
      bindBoxData.storageBoxBarCode = storageBoxBarcode.value;
      bindBoxData.goodsList = new Array<GoodsInBox>();

      // let tableGoodSItems = tableGoodSDatas.items as DataItem[];
      for (let index = 0; index < tableDataSource.length; index++) {
        if(tableDataSource[index].quantity == 0 || tableDataSource[index].quantity == undefined){
          errormsg2.value = '物料数量为空不能组盘'
          return
        }
        let DataItem: GoodsInBox = new GoodsInBox();
        DataItem.goodsId = tableDataSource[index].goodsId as number;
        DataItem.quantity = tableDataSource[index].quantity as number;
        DataItem.goodsName = tableDataSource[index].goodsName;
        DataItem.goodsCode = tableDataSource[index].goodsCode;
        DataItem.goodsProperty1 = tableDataSource[index].dataCode as string;
        DataItem.goodsProperty2 = tableDataSource[index].supplierCode as string;
        DataItem.goodsNumber = tableDataSource[index].capacity as number * (tableDataSource[index].quantity as number)
        bindBoxData.goodsList.push(DataItem);
      }
      console.log(bindBoxData);
      await bindGoodss(bindBoxData).then(() => {
        errormsg2.value = '组盘成功'
      }).catch((response)=>{
        errormsg2.value = '组盘失败:'+response.error.message
      });
    }

    async function createIn() {
      if (storageBoxBarcode.value == '') {
        errormsg1.value = '容器条码为空'
        return;
      }
      if (scell.value == '') {
        message.warn('入库库位为空');
        return;
      }
      if (tableDataSource == undefined) {
        errormsg2.value = '组盘数据为空'
        return;
      }

      let bindBoxData: CreateBindBoxStockTaskDto = new CreateBindBoxStockTaskDto();
      bindBoxData.stockBarcode = storageBoxBarcode.value;
      bindBoxData.goodsList = new Array<GoodsInBox>();
      bindBoxData.manageTypeCode = 'CTUNPFullStockIn';
      bindBoxData.startCellCode = scell.value; 
      for (let index = 0; index < tableDataSource.length; index++) {
        let DataItem: GoodsInBox = new GoodsInBox();
        if(tableDataSource[index].quantity == 0 || tableDataSource[index].quantity == undefined){
          errormsg2.value = '物料数量为空不能组盘'
          return
        }
        DataItem.goodsId = tableDataSource[index].goodsId as number;
        DataItem.quantity = tableDataSource[index].quantity as number;
        DataItem.goodsName = tableDataSource[index].goodsName;
        DataItem.goodsCode = tableDataSource[index].goodsCode;
        DataItem.goodsProperty1 = tableDataSource[index].dataCode as string;
        DataItem.goodsProperty2 = tableDataSource[index].supplierCode as string;
        DataItem.goodsNumber = tableDataSource[index].capacity as number * (tableDataSource[index].quantity as number)
        bindBoxData.goodsList.push(DataItem);
      }
      await createBindBoxIn(bindBoxData).then(() => {
        errormsg2.value = '创建组盘入库成功'
        reset();
      }).catch((response)=>{
        errormsg2.value = '创建组盘入库失败:'+response.error.message
      });
    }
    //获取焦点
      const Ref =ref()
      const Ref2 =ref()
      onMounted(()=>{
              Ref.value.focus()                             
          })




      function handleChange (value: string) {
        console.log(value);
      };

      async function scanQRcode() {
        if(QRcode.value.length != 21 && QRcode.value.length != 25){
          errormsg2.value = "二维码违规无法正常识别"
          return
        }
        let dataCode = QRcode.value.slice(0,6);
        let supplierCode = QRcode.value.slice(6,10);
        let ProcessNo =QRcode.value.slice(10,12);
        let capacity = ~~QRcode.value.slice(21);
        

        if(ProcessNo == "11"){
          ProcessNo = "来料检验"
        }else if(ProcessNo == "20"){
          ProcessNo = "热处理工序"
        }else if(ProcessNo == "23"){
          ProcessNo = "双端面工序"
        }
        let goodCode = QRcode.value.slice(12,21);
        console.log(goodCode)
        let findGoods:GoodsInBox[] = [];
          await getGoodsByCodeAsync(goodCode).then((res)=>{
            findGoods = res
          });
          if (findGoods == undefined) {
          errormsg2.value = "未查询到的该物料"
          return;
          }
          tableDataSource.length = 0
        let goodsItemData: DataItem = new DataItem();
          goodsItemData.goodsId = findGoods[0].goodsId;
          goodsItemData.goodsCode = findGoods[0].goodsCode;
          goodsItemData.goodsName = findGoods[0].goodsName;
          goodsItemData.goodsSpec = findGoods[0].goodsSpec;
          goodsItemData.quantity = undefined;
          goodsItemData.goodsUnits = findGoods[0].goodsConstProperty1;
          goodsItemData.ProcessNo = ProcessNo;
          goodsItemData.dataCode = dataCode;
          goodsItemData.supplierCode = supplierCode;
          goodsItemData.capacity = capacity;
          tableDataSource.push(goodsItemData);
          errormsg2.value = "扫码成功"
      }
    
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
          bindBox,
          createIn,
          Ref,
          Ref2,
          errormsg1,
          errormsg2,
          scanStorageBoxBarcode,
          options,
          handleChange,
          value,
          scanQRcode,
          QRcode,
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
      //margin-bottom: 10px;
    }

    ::v-deep .ant-input{
      font-size: 25px;
      //color: red;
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
