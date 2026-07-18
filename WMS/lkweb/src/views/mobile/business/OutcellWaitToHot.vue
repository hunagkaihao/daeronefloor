<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header title="热处理翻斗叫料" class="site-page-header" style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/mobilehome')">
        <template #extra>
          <a-space style="line-height: 32px;">


            <a-dropdown>
              <a class="ant-dropdown-link" @click.prevent>
                <!-- {{getUserInfo.realName}}               -->
              </a>
              <template #overlay>
                <a-menu>
                  <a-menu-item>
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
          <h1>目标库位:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input v-model:value="scell" placeholder="扫描目标储位" :allowClear="true" @focus="focusFn">
          <template #prefix>
            <scan-outlined />
          </template>

        </a-input>
        <a-input v-model:value="errormsg1" disabled="false" placeholder="提示信息" />
      </a-col>
    </a-row>
    <br>
    <!-- <a-row>
      <a-col :span="5">
        <div class="htext">
          <h1>料号:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input v-model:value="QRcode" placeholder="扫描卡片二维码" :allowClear="true" @keyup.enter="scanGood"
          @focus="focusFn">
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>

      </a-col>
    </a-row> -->
    <!-- <a-row>
      <a-col :span="5">

      </a-col>
      <a-col :span="18">
        <a-input v-model:value="goodsName" placeholder="物料名称" disabled="true" :allowClear="true">

        </a-input>
      </a-col>
    </a-row> 

    <br />-->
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
      <a-col :span="5">
        <div class="htext">
          <h1>空箱编号:</h1>
        </div>
      </a-col>
      <a-col :span="6">
        <div class="cell">
          <a-input type="text" v-model:value="emptyBoxCode" placeholder="扫描空箱编号" :allowClear="true" @focus="focusFn">
            <template #prefix>
              <scan-outlined />
            </template>
          </a-input>
        </div>
      </a-col>
    </a-row>


    <BasicTable @register="registerTable">
      <template #toolbar>
        <a-button @click="createRKMOut" preIcon="ant-design:swap-outlined" type="primary" style="margin-left: 10px"
          :disabled="!emptyBoxCode || emptyBoxCode.trim() === ''">
          {{ t('热翻斗空满交换') }}
        </a-button>
        <a-button @click="createOut" preIcon="ant-design:plus-circle-outlined" type="primary" style="margin-left: 10px"
          :disabled="false">
          {{ t('创建出库') }}
        </a-button>

      </template>

    </BasicTable>

  </div>
  <!-- <BoxBindShelf v-model:visible="bindModalShow" :storageBoxBarcode="storageBoxBarcode" ></BoxBindShelf> -->
</template>

<script lang="ts">
import { defineComponent, ref, computed, onMounted, reactive } from 'vue';
import { ScanOutlined } from '@ant-design/icons-vue';
import { message } from 'ant-design-vue';
import { CloseCircleOutlined, TableOutlined } from '@ant-design/icons-vue';
import { useMessage } from '/@/hooks/web/useMessage';
import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
import { useI18n } from '/@/hooks/web/useI18n';

import {
  tableColumns,
  DataItem,
  getGoodsByCode,
  rclfdCreateGoodsOut,
  createRKMGoodsOut,
  //getCustomTableList,
  getCustomTableList2,
} from './outCell';
import {
  PickAssignDto,
  StorageBoxDetailDto,
  GoodsOutDto,
  GoodsInBox,
  GetDefaultLocationServiceProxy,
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
    let jobnumber = ref<string>('')
    let emptyBoxCode = ref<string>('')
    let outwarehouse = ref<string>('待热处理边库');
    let inwarehouse = ref<string>('热处理翻斗');
    let Processstatus = ref<string>('热处理')
    let tableDataSource = reactive<DataItem[]>([]);
    let scell = ref<string>('')

    const { createConfirm } = useMessage();
    const { t } = useI18n();
    let goodsCodeNo = ref<string>('');
    let goodsName = ref<string>('');
    let errormsg1 = ref<string>('');
    let selectGoods = ref<string>('');
    let myExpandedRowKeys = ref<string[]>([]);
    let QRcode = ref<string>('')

    let innerData = reactive<PickAssignDto[][]>([]);

    const keyword = ref<string>('');
    function onSearch(value: string) {
      keyword.value = value;
    }

    // table配置
    const [registerTable, { reload, getRawDataSource, getDataSource, setTableData, clearSelectedRowKeys, getSelectRows

    }] = useTable({
      columns: tableColumns,

      api: customGetTableListAsync,
      //dataSource: tableDataSource,
      title:"热处理待转区物料:",
      showTableSetting: false,
      //useSearchForm: true,
      bordered: true,
      canResize: false,
      showIndexColumn: false,
      rowKey: 'id', //设置选择项的key
      rowSelection: { type: 'radio' }, // 可尝试其它设置
      maxHeight: 450,

    });

    async function customGetTableListAsync(params) {
      clearSelectedRowKeys(); //解决刷新后数据不同步的问题
      console.log(params)
      params.GoodsCode = goodsCodeNo.value
      return await getCustomTableList2(params);
    }


    /**
     * 创建物料出库且空满交换-使用RKM001模板
     */
    async function createRKMOut() {
      let b = getSelectRows() as StorageBoxDetailDto[]
      if (scell.value == '') {
        message.error('出库库位为空');
        return;
      }
      if (b.length == 0) {
        message.warning('请先选择物料');
        return;
      }
      if (!emptyBoxCode.value || emptyBoxCode.value.trim() === '') {
        message.warning('请先输入空箱编号');
        return;
      }
      
      // 校验必须选择92-4-1的库位
      const cellCode = b[0].cellCode;
      if (cellCode !== '92-4-1') {
        message.warning('请先出输送线前一个容器（92-4-1）');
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
        params.goodsProperty2 = b[index].goodsProperty2
      }
      params.workerCode = jobnumber.value;
      params.outWarehouse = outwarehouse.value;
      params.inWarehouse = inwarehouse.value;
      params.endCode = scell.value
      params.emptyBoxCode = emptyBoxCode.value; // 传递空箱编号

      await createRKMGoodsOut(params).then(() => {
        message.success('创建物料出库且空满交换成功');
        emptyBoxCode.value = ''; // 清空空箱编号
        reload();
      }).catch((respose) => {
        message.error(respose.error.message);
      });
      clearSelectedRowKeys();
    }

    /**
     * 创建物料出库
     */

    async function createOut() {
      let b = getSelectRows() as StorageBoxDetailDto[]
      if (scell.value == '') {
        message.error('出库库位为空');
        return;
      }
      if (b.length == 0) {
        message.warning('请先选择物料');
        return;
      }
      
      // 校验必须选择92-4-1的库位
      const cellCode = b[0].cellCode;
      if (cellCode !== '92-4-1') {
        message.warning('请先出输送线前一个容器（92-4-1）');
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
        params.goodsProperty2 = b[index].goodsProperty2
      }
      params.workerCode = jobnumber.value;
      params.outWarehouse = outwarehouse.value;
      params.inWarehouse = inwarehouse.value;
      params.endCode = scell.value

      await rclfdCreateGoodsOut(params).then(() => {
        message.success('创建物料出库成功');
        reload();
      }).catch((respose) => {
        message.error(respose.error.message);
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


    async function scanGood() {
      if (QRcode.value.length != 21 && QRcode.value.length != 25) {
        goodsName.value = "二维码违规无法正常识别"
        return
      }
      goodsCodeNo.value = QRcode.value.slice(12, 21);
      let findGoods: GoodsInBox[] = [];
      await getGoodsByCode(goodsCodeNo.value).then((res) => {
        findGoods = res
      });
      if (findGoods == undefined) {
        goodsName.value = '未查询到的该物料'
        return;
      }
      goodsName.value = findGoods[0].goodsSpec as string;

      reload();

    }

    function focusFn(e) {
      e.target.setAttribute('readonly', 'readonly');
      setTimeout(() => {
        e.target.removeAttribute('readonly');
      }, 200);
    }

    /**
     * 页面加载时自动获取默认库位
     */
    onMounted(async () => {
      try {
        const _getDefaultLocationServiceProxy = new GetDefaultLocationServiceProxy();
        const defaultLocation = await _getDefaultLocationServiceProxy.getDefaultLocation('热处理翻斗叫料');
        if (defaultLocation) {
          scell.value = defaultLocation;
        }
      } catch (error) {
        console.error('获取默认库位失败:', error);
        message.error('获取默认库位失败');
      }
    });

    return {
      focusFn,
      scanGood,
      errormsg1,
      scell,
      registerTable,
      t,
      QRcode,
      reload,
      goodsCodeNo,
      goodsName,
      createOut,
      createRKMOut,
      reset,
      onSearch,
      selectGoods,
      tableDataSource,
      innerData,
      myExpandedRowKeys,
      getSelectRows,
      outwarehouse,
      inwarehouse,
      jobnumber,
      emptyBoxCode,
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

.htext {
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