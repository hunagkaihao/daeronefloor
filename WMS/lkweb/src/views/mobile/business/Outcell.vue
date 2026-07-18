<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header title="基准面叫料" class="site-page-header" style="border: 1px solid rgb(235, 237, 240)"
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
    <a-row>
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
    </a-row>
    <a-row>
      <a-col :span="5">

      </a-col>
      <a-col :span="18">
        <a-input v-model:value="goodsName" placeholder="物料名称" disabled="true" :allowClear="true">

        </a-input>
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
          <a-input type="text" v-model:value="jobnumber">
            <template #prefix>
              <scan-outlined />
            </template>
          </a-input>
        </div>
      </a-col>
    </a-row>



    <BasicTable @register="registerTable"> 
      <template #toolbar>

        <a-button @click="createOut" preIcon="ant-design:plus-circle-outlined" type="primary" style="margin-left: 10px">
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
import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
import { useI18n } from '/@/hooks/web/useI18n';

import {
  tableColumns,
  DataItem,
  createGoodsOut,
  getGoodsByCode,
  getCustomTableList,
  getCustomTableListFifoWindow,
  hasEarlierBatchSameMaterialAmongRows,
} from './outCell';
import {
  PickAssignDto,
  StorageBoxDetailDto,
  GoodsOutDto,
  GoodsInBox,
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
    let jobnumber= ref<string>('')
    let outwarehouse = ref<string>('热处理完工库');
    let inwarehouse = ref<string>('基准面线边库');
    let Processstatus = ref<string>('热处理')
    let tableDataSource = reactive<DataItem[]>([]);
    let scell = ref<string>('')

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
    const [registerTable, { reload, setTableData, clearSelectedRowKeys, getSelectRows }] = useTable({
      columns: tableColumns,

      api: customGetTableListAsync,
      //dataSource: tableDataSource,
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
      return await getCustomTableList(params);
    }


    /**
     * 创建物料出库
     */

    async function createOut() {
      let b = getSelectRows() as StorageBoxDetailDto[]
      if (scell.value == '') {
        errormsg1.value = '出库库位为空'
        return;
      }
      if (b.length == 0) {
        goodsName.value = '请先选择物料'
        return;
      }
      try {
        const fifoRows = await getCustomTableListFifoWindow(goodsCodeNo.value);
        if (hasEarlierBatchSameMaterialAmongRows(b, fifoRows)) {
          message.warning('请先处理更早批次。');
          return;
        }
      } catch (e: any) {
        message.error(e?.error?.message || e?.message || '校验更早批次失败，请稍后重试');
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
      params.outWarehouse =  outwarehouse.value;
      params.inWarehouse =inwarehouse.value;
      params.endCode = scell.value

      await createGoodsOut(params).then(() => {
        errormsg1.value = '创建物料出库成功'
      }).catch((respose) => {
        errormsg1.value = respose.error.message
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