<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header title="热处理完工组盘入库" class="site-page-header" style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/mobilehome')">
        <!-- <template #extra>
          <a-space style="line-height: 32px">
            <a-dropdown>
              <a class="ant-dropdown-link" @click.prevent> </a>
              <template #overlay>
                <a-menu>
                  <a-menu-item>
                    <a @click="">退出</a>
                  </a-menu-item>
                </a-menu>
              </template>
</a-dropdown>
</a-space>
</template> -->
      </a-page-header>
    </div>
    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>容器条码:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input v-model:value="storageBoxBarcode" placeholder="扫描容器" ref="Ref" :allowClear="true"
          @keyup.enter="scanStorageBoxBarcode" @focus="focusFn">
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>
        <a-input v-model:value="errormsg1" disabled="false" class="my_input" placeholder="提示信息" />
      </a-col>
    </a-row>
    <br />
    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>物料名称:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input v-model:value="QRcode" placeholder="扫描卡片二维码" ref="Ref2" :allowClear="true" @keyup.enter="scanQRcode"
          @focus="focusFn">
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>
        <a-input v-model:value="errormsg2" disabled="false" class="my_input" placeholder="提示信息" />
      </a-col>
    </a-row>
    <br />

    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>当前库位:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input v-model:value="scell" placeholder="扫描当前库位" :allowClear="true" @focus="focusFn">
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>
      </a-col>
    </a-row>

    <br />
    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>工序状态:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-input disabled="false" type="text" v-model:value="Processstatus" />
        </div>
      </a-col>

      <a-col :span="5">
        <div class="htext">
          <h1>物料状态:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-select v-model:value="selectedStatus" style="width: 100%" placeholder="选择状态">
            <a-select-option value="合格">合格</a-select-option>
            <a-select-option value="让步接收">让步接收</a-select-option>
            <a-select-option value="退货">退货</a-select-option>
            <a-select-option value="异常">异常</a-select-option>
          </a-select>
        </div>
      </a-col>
    </a-row>

    <br />
    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>调出仓库:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-input disabled="false" type="text" v-model:value="outwarehouse" />
        </div>
      </a-col>

      <a-col :span="5">
        <div class="htext">
          <h1>调入仓库:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-input disabled="false" type="text" v-model:value="inwarehouse" />
        </div>
      </a-col>
    </a-row>

    <br />
    <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>工&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;号:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-input type="text" v-model:value="jobnumber" placeholder="扫描工号">
            <template #prefix>
              <scan-outlined />
            </template>
          </a-input>
        </div>
      </a-col>
    </a-row>

    <h1 style="margin-left: 15px">物料详情</h1>
    <!-- <div style="height:400px;overflow:hidden;"> -->
    <div style="height: 400px; overflow: hidden; overflow-x: hidden; overflow-y: scroll">
      <a-list item-layout="horizontal" :data-source="tableDataSource" :bordered="true">
        <!-- <template #header>



   </template> -->
        <template #renderItem="{ item }">
          <a-list-item>
            <a-list-item-meta>
              <template #title>
                <!-- <a> 料号：{{item.goodsCode}}</a> -->
                <!-- <a> 规格：{{item.goodsSpec}}</a> -->
                <!-- <a> 品名：{{item.goodsName}}</a> -->
                <!-- <br> -->
                <a> 批号：{{ item.dataCode }}</a>
                <br />
                <a> 供应商：{{ item.supplierCode }}</a>
                <br />
                <a> 工序号：{{ item.ProcessNo }}</a>
                <br />

                <a> 料号：{{ item.goodsCode }}</a>
                <br />
                <a> 物料名称：{{ item.goodsSpec }}</a>
                <br />
                <!-- <div> 物料批号:<a-input v-model:value="item.goodsBatchNo" :min="0" size="small" width="10px"/></div> -->
                <!-- <div>
          数量：
          <a-input v-model:value="item.quantity"  size="small" width="10px"/> 
        </div> -->
                <a-row>
                  <a-col :span="5">质量:</a-col>
                  <a-col :span="10">
                    <a-input v-model:value="item.quantity" size="small" />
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

    <div style="height: 49px"> </div>
    <div class="tab-bar">
      <!-- <a-button @click="bindBox" type="primary" class="btn_4"> 组盘 </a-button> -->
      <a-button @click="reset" type="primary" class="btn_4"> 重置 </a-button>
      <a-button @click="createIn" type="primary" class="btn_4"> 组盘入库 </a-button>
    </div>
  </div>

  <!-- <BoxBindShelf v-model:visible="bindModalShow" :storageBoxBarcode="storageBoxBarcode" ></BoxBindShelf> -->
</template>

<script lang="ts">
import { defineComponent, ref, computed, onMounted, reactive } from 'vue';
import { ScanOutlined, TableOutlined } from '@ant-design/icons-vue';
import { CloseCircleOutlined } from '@ant-design/icons-vue';
import { message } from 'ant-design-vue';
import {
  getGoodsByCodeAsync,
  pageBoxDetailsByCode,
  bindGoodss,
  createBindBoxIn,
  DataItem,getlocationcode,
} from './Incell';
import {
  CreateStorageBoxDto, GoodsInBox, BindGoodssInput, CreateBindBoxStockTaskDto
} from '/@/services/ServiceProxies';
import { BasicTable, TableAction, } from '/@/components/Table';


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
    let jobnumber = ref<string>('');
    let outwarehouse = ref<string>('热处理线边库');
    let inwarehouse = ref<string>('热处理完工库');
    let selectedStatus = ref<string>('');
    let Processstatus = ref<string>('热处理')
    let scell = ref<string>('')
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


    onMounted(async () => {
      try {
        // 调用函数并将参数传递为“热处理组盘入库”
        const defaultLocation = await getlocationcode('热处理组盘入库');
        scell.value = defaultLocation; // 将获取的默认库位码设置为 scell 的值
      } catch (error) {
        console.error('Error fetching default location code:', error);
      }
    });

    function reset() {
      //scell.value = '';
      planCode.value = '';
      good.value = '';
      storageBoxBarcode.value = '';
      tempBoxCode = '';
      tableDataSource.length = 0;
      QRcode.value = '';
      errormsg1.value = '';
      errormsg2.value = '';
      selectedStatus.value = '';
      jobnumber.value='';
    }




    async function scanStorageBoxBarcode() {
      if (storageBoxBarcode.value !== '') {
        if (storageBoxBarcode.value == tempBoxCode) {
          return
        }
        tempBoxCode = storageBoxBarcode.value;
        let boxparams: CreateStorageBoxDto =
          new CreateStorageBoxDto();
        boxparams.storageBoxBarcode = storageBoxBarcode.value;
        tableDataSource.length = 0
        await pageBoxDetailsByCode(boxparams).then((result) => {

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
        }).catch((response) => {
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
        if (tableDataSource[index].quantity == 0 || tableDataSource[index].quantity == undefined) {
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
      }).catch((response) => {
        errormsg2.value = '组盘失败:' + response.error.message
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
      bindBoxData.workerCode = jobnumber.value;
      bindBoxData.outWarehouse =  outwarehouse.value;
      bindBoxData.inWarehouse =inwarehouse.value;

      for (let index = 0; index < tableDataSource.length; index++) {
        let DataItem: GoodsInBox = new GoodsInBox();
        if (tableDataSource[index].quantity == 0 || tableDataSource[index].quantity == undefined) {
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
        DataItem.processStatus = Processstatus.value ;
        DataItem.materialstatus = selectedStatus.value;
        bindBoxData.goodsList.push(DataItem);
      }
      await createBindBoxIn(bindBoxData).then(() => {
        errormsg2.value = '创建组盘入库成功'
        reset();
      }).catch((response) => {
        errormsg2.value = '创建组盘入库失败:' + response.error.message
      });
    }
    //获取焦点
    const Ref = ref()
    const Ref2 = ref()
    onMounted(() => {
      Ref.value.focus()
    })




    function handleChange(value: string) {
      console.log(value);
    };

    async function scanQRcode() {
      if (QRcode.value.length != 21 && QRcode.value.length != 25) {
        errormsg2.value = "二维码违规无法正常识别"
        return
      }
      let dataCode = QRcode.value.slice(0, 6);
      let supplierCode = QRcode.value.slice(6, 10);
      let ProcessNo = QRcode.value.slice(10, 12);
      let capacity = ~~QRcode.value.slice(21);


      if (ProcessNo == "11") {
        ProcessNo = "来料检验"
      } else if (ProcessNo == "20") {
        ProcessNo = "热处理工序"
      } else if (ProcessNo == "23") {
        ProcessNo = "双端面工序"
      }
      let goodCode = QRcode.value.slice(12, 21);
      console.log(goodCode)
      let findGoods: GoodsInBox[] = [];
      await getGoodsByCodeAsync(goodCode).then((res) => {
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

    function focusFn(e) {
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
      Processstatus,
      selectedStatus,
      outwarehouse,
      inwarehouse,
      jobnumber,
    };
  },
});
</script>
<style scoped>
.btn_4 {
  /* margin-left: 9px; */
  margin: auto;
  margin-top: 10px;
  margin-bottom: 10px;
}

.my_input {
  color: red;
}

.htext {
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
