<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
    <a-page-header
      title="组盘入库"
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
  <a-row >
    <a-col :span="5">
      <div class="htext">
      <h1>容器条码:</h1>
      </div>
    </a-col>
    <a-col :span="18">
      <a-input v-model:value="storageBoxBarcode" placeholder="扫描容器" ref="Ref" :allowClear="true"  @keyup.enter="scanStorageBoxBarcode" @focus="focusFn" >
      <template #prefix>
        <scan-outlined />
      </template>

      </a-input>
      <a-input v-model:value="errormsg1" disabled="false" placeholder="提示信息" />
    </a-col>
  </a-row>
  <br>
  <a-row>
      <a-col :span="5">
          <div class="htext">
              <h1 >物料名称:</h1>
          </div>
      </a-col>
      <a-col :span="18">
          <!-- <a-select
            ref="Ref1"
            v-model:value="value"
            showSearch
            style="width: 100%"
            allowClear
            @select="select"
            @search="search"
            :filterOption="filterOption">
            <a-select-option v-for="item in options" :key="item.goodsCode" :value="item.goodsCode">
              {{ item.goodsSpec }}  {{ item.goodsCode}}
            </a-select-option>
          </a-select> -->
          <a-input v-model:value="QRcode" placeholder="扫描卡片二维码" :allowClear="true"  @keyup.enter="scanQRcode" @focus="focusFn" >
          <template #prefix>
            <scan-outlined />
          </template>
          </a-input>
          <a-input v-model:value="errormsg2" disabled="false" placeholder="提示信息" />
      </a-col>
  </a-row>
      
<br>

  <a-row>
      <a-col :span="5">
          <div class="htext">
              <h1 >当前库位:</h1>
          </div>
      </a-col>
      <a-col :span="18">
          <a-input
              v-model:value="scell"
              placeholder="扫描当前库位"
                  :allowClear="true"
                  @focus="focusFn" 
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
  <h1 style="margin-left:15px;">物料详情</h1>
  <!-- <div style="height:400px;overflow:hidden;"> -->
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
          <!-- <a> 料号：{{item.goodsCode}}</a> -->
          <!-- <a> 规格：{{item.goodsSpec}}</a> -->
          <!-- <a> 品名：{{item.goodsName}}</a> -->
          <!-- <br> -->
          <a> 批号：{{item.dataCode}}</a>
          <br>
          <a> 供应商：{{item.supplierCode}}</a>
          <br>
          <a> 工序号：{{item.ProcessNo}}</a>
          <br>
          
          <a> 料号：{{item.goodsCode}}</a>
          <br>
          <a> 物料名称：{{item.goodsSpec}}</a>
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

<!-- </div> -->




  
    <div style="height: 49px;">

    </div>
    <div class="tab-bar">
    
          <a-button @click="bindBox"  type="primary" class="btn_4">
            组盘
          </a-button>
          <a-button @click="reset"  type="primary" class="btn_4">
            重置
          </a-button>
          <a-button @click="createIn"  type="primary" class="btn_4">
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
  getTableListAsync2,
  createBindBoxIn,
  DataItem,
  getMatListByScanOrderNo
} from './Incell';
  import {
      CreateStorageBoxDto,GoodsInBox,BindGoodssInput,CreateBindBoxStockTaskDto,PagingGoodsListInput, GoodsDto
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
    }

      async function scanGood(){
        // let result = tableDataSource.find(item => item.goodsCode===good.value)
        // if(result != undefined){
        //   message.warn('该物料已存在');
        //   return;
        // }
        let findGoods:GoodsInBox[] = [];
          await getGoodsByCodeAsync(good.value).then((res)=>{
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
          //goodsItemData.planListId = findGoods[0].planListId;
          //goodsItemData.goodsBatchNo = findGoods[0].goodsBatchNo;
          //goodsItemData.goodsUnits = findGoods[0].goodsUnits;
          goodsItemData.quantity = 1;
          goodsItemData.goodsUnits = findGoods[0].goodsConstProperty1;
          tableDataSource.push(goodsItemData);

          good.value = '';
      }

      async function scanPlanCode(){
          if(planCode.value == ''){
          message.warn('请先输入单据')
          return
          }
          await getMatListByScanOrderNo(planCode.value).then((result)=>{
        
          result?.forEach((element) => {
            let goodsItemData: DataItem = new DataItem();
            goodsItemData.goodsId = element.goodsId;
            goodsItemData.goodsCode = element.goodsCode;
            goodsItemData.goodsName = element.goodsName;
            goodsItemData.goodsSpec = element.goodsSpec;
            goodsItemData.quantity = element.quantity;
            //goodsItemData.planListId = element.planListId;
            goodsItemData.goodsUnits = element.goodsUnits;
            goodsItemData.goodsBatchNo = element.goodsBatchNo;
            tableDataSource.push(goodsItemData);
          });

       })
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
            //goodsItemData.planListId = element.planListId;
            goodsItemData.goodsUnits = element.goodsConstProperty1;
            goodsItemData.goodsBatchNo = element.goodsBatchNo;
            goodsItemData.goodsProperty1 = element.goodsProperty1;
            goodsItemData.dataCode = element.goodsProperty1;
            tableDataSource.push(goodsItemData);
          })
          }).catch((response)=>{
        message.error(response.error.message);
      });
      }
      }

      async function bindBox() {
      if (storageBoxBarcode.value == '') {
        message.warn('容器条码为空');
        errormsg1.value = '容器条码为空'
        return;
      }
      //let tableGoodSDatas = (await getDataSource<any>()) as DataItem[];
      if (tableDataSource == undefined) {
        message.warn('组盘数据为空');
        errormsg2.value = '容器条码为空'
        return;
      }

      let bindBoxData: BindGoodssInput = new BindGoodssInput();
      bindBoxData.storageBoxBarCode = storageBoxBarcode.value;
      bindBoxData.goodsList = new Array<GoodsInBox>();

      // let tableGoodSItems = tableGoodSDatas.items as DataItem[];
      for (let index = 0; index < tableDataSource.length; index++) {
        let DataItem: GoodsInBox = new GoodsInBox();
        DataItem.goodsId = tableDataSource[index].goodsId as number;
        DataItem.quantity = tableDataSource[index].quantity as number;
        //0DataItem.goodsBatchNo = tableDataSource[index].goodsBatchNo as string;
        
        DataItem.goodsProperty1 = tableDataSource[index].dataCode as string;
        DataItem.goodsProperty2 = tableDataSource[index].supplierCode as string;
        //DataItem.planListId = tableDataSource[index].planListId as number;
        bindBoxData.goodsList.push(DataItem);
      }
      console.log(bindBoxData);
      await bindGoodss(bindBoxData).then(() => {
        message.success('组盘成功');
        errormsg1.value = '组盘成功'
      }).catch((response)=>{
        message.error('组盘失败:'+response.error.message);
        errormsg1.value = '组盘失败:'+response.error.message
      });
    }

    async function createIn() {
      if (storageBoxBarcode.value == '') {
        message.warn('容器条码为空');
        errormsg1.value = '容器条码为空'
        return;
      }
      if (scell.value == '') {
        message.warn('入库库位为空');
        return;
      }
      if (tableDataSource == undefined) {
        message.warn('组盘数据为空');
        errormsg2.value = '组盘数据为空'
        return;
      }

      let bindBoxData: CreateBindBoxStockTaskDto = new CreateBindBoxStockTaskDto();
      bindBoxData.stockBarcode = storageBoxBarcode.value;
      bindBoxData.goodsList = new Array<GoodsInBox>();
      bindBoxData.manageTypeCode = 'CTUNPFullStockIn';
      bindBoxData.startCellCode = scell.value; 
      for (let index = 0; index < tableDataSource.length; index++) {
        let goodsInBox: GoodsInBox = new GoodsInBox();
        
        goodsInBox.goodsId = tableDataSource[index].goodsId as number;
        goodsInBox.quantity = tableDataSource[index].quantity as number;
        goodsInBox.goodsProperty1 = tableDataSource[index].dataCode as string;
        goodsInBox.goodsProperty2 = tableDataSource[index].supplierCode as string;
        //goodsInBox.goodsBatchNo = tableGoodSDatas[index].goodsBatchNo as string;
        bindBoxData.goodsList.push(goodsInBox);
      }
      await createBindBoxIn(bindBoxData).then(() => {
        message.success('创建组盘入库成功');
        errormsg1.value = '创建组盘入库成功'
        reset();
      }).catch((response)=>{
        message.error('创建组盘入库失败:'+response.error.message);
        errormsg1.value = '创建组盘入库失败:'+response.error.message
      });
    }
    //获取焦点
      const Ref =ref()

      onMounted(()=>{
              Ref.value.focus()                             
          })



      async function filterOption(inputValue, option) {
        let currentOption
        console.log(inputValue);
        //n(inputValue);

          // for (let index = 0, len = options.length; index < len; index++) {
          //   const element = options[index]
            
          //       if (element.id === option.value) {
          //         currentOption = element
          //         break
          //       }
          //     }
            //return currentOption.goodsSpec.includes(inputValue) 

      }
      async function n(inputValue){
        let params = new PagingGoodsListInput()
        params.pageIndex = 1
        params.pageSize = 100
        params.goodsSpec = inputValue
        //options.length = 0
        //获取类似值前10中
        await getTableListAsync2(params).then((result)=>{
          var res  = result.items
          console.log(res)
          for(let index = 0; index < result.items.length;  index++){
              let goodss = new DataItem()
              goodss.goodsName = result.items[index].goodsName
              goodss.goodsId = result.items[index].id;
              goodss.goodsCode = result.items[index].goodsCode;
              goodss.goodsSpec = result.items[index].goodsSpec;
              options.push(goodss)
              //console.log(index)
          }
          
        })
      }

      function handleChange (value: string) {
        console.log(value);
      };
      function select(value){
        //添加物料
        good.value = value
        scanGood()
      }
      async function scanQRcode() {
        if(QRcode.value.length != 21){
          message.error("二维码违规无法正常识别")
          errormsg2.value = "二维码违规无法正常识别"
          return
        }
        let dataCode = QRcode.value.slice(0,6);
        let supplierCode = QRcode.value.slice(6,10);
        let ProcessNo =QRcode.value.slice(10,12);
        if(ProcessNo == "11"){
          ProcessNo = "来料检验"
        }else if(ProcessNo == "20"){
          ProcessNo = "热处理工序"
        }else if(ProcessNo == "23"){
          ProcessNo = "双端面工序"
        }
        let goodCode = QRcode.value.slice(12);
        console.log(goodCode)
        let findGoods:GoodsInBox[] = [];
          await getGoodsByCodeAsync(goodCode).then((res)=>{
            findGoods = res
          });
          if (findGoods == undefined) {
          message.warn('未查询到的该物料');
          errormsg2.value = "未查询到的该物料"
          return;
          }
          tableDataSource.length = 0
        let goodsItemData: DataItem = new DataItem();
          goodsItemData.goodsId = findGoods[0].goodsId;
          goodsItemData.goodsCode = findGoods[0].goodsCode;
          goodsItemData.goodsName = findGoods[0].goodsName;
          goodsItemData.goodsSpec = findGoods[0].goodsSpec;
          goodsItemData.quantity = 1;
          goodsItemData.goodsUnits = findGoods[0].goodsConstProperty1;
          goodsItemData.ProcessNo = ProcessNo;
          goodsItemData.dataCode = dataCode;
          goodsItemData.supplierCode = supplierCode;
          tableDataSource.push(goodsItemData);
        
      }
     async function search(inputValue){
        let params = new PagingGoodsListInput()
        params.pageIndex = 1
        params.pageSize = 100
        params.goodsSpec = inputValue
        options.length = 0
        //获取类似值前10中
        await getTableListAsync2(params).then((result)=>{
          var res  = result.items
          console.log(res)
          for(let index = 0; index < result.items.length;  index++){
              let goodss = new DataItem()
              goodss.goodsName = result.items[index].goodsName
              goodss.goodsId = result.items[index].id;
              goodss.goodsCode = result.items[index].goodsCode;
              goodss.goodsSpec = result.items[index].goodsSpec;
              options.push(goodss)
              //console.log(index)
          }
          
        })
      }
      function focusFn(e){
         e.target.setAttribute('readonly', 'readonly');
          setTimeout(() => {
            e.target.removeAttribute('readonly');
          }, 200);            
        }
        
      return {

          scell,
          good,
          planCode,
          storageBoxBarcode,
          tableDataSource,
          reset,
          bindBox,
          createIn,
          scanGood,
          Ref,
          errormsg1,
          errormsg2,
          scanPlanCode,
          scanStorageBoxBarcode,
          filterOption,
          options,
          handleChange,
          select,
          value,
          search,
          scanQRcode,
          QRcode,
          focusFn,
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
