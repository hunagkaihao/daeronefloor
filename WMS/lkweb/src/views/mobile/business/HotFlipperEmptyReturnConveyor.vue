<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header
        title="热翻空箱入大输送线上层"
        class="site-page-header"
        style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/mobilehome')"
      >
        <template #extra>
          <a-space style="line-height: 32px">
            <a-dropdown>
              <a class="ant-dropdown-link" @click.prevent></a>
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
          <h1>容器条码:</h1>
        </div>
      </a-col>
      <a-col :span="18">
        <a-input
          v-model:value="storageBoxBarcode"
          placeholder="扫描容器"
          ref="Ref"
          :allowClear="true"
          @keyup.enter="scanStorageBoxBarcode"
          @focus="focusFn"
        >
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>
        <a-input v-model:value="errormsg" disabled="false" placeholder="提示信息" />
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
        <a-input v-model:value="errormsg2" disabled="false" placeholder="提示信息" />
      </a-col>
    </a-row>

    <div
      style="
        height: 400px;
        overflow: hidden;
        overflow-x: hidden;
        overflow-y: scroll;
      "
    >
      <a-list item-layout="horizontal" :data-source="tableDataSource" :bordered="true">
        <template #renderItem="{ item }">
          <a-list-item>
            <a-list-item-meta>
              <template #title>
                <a> 料号：{{ item.goodsCode }}</a>
                <a> 品名：{{ item.goodsName }}</a>
                <br />
                <a> 规格：{{ item.goodsSpec }}</a>
                <a> 镀层：{{ item.goodsUnits }}</a>
                <br />
                <a-row>
                  <a-col :span="5">数量:</a-col>
                  <a-col :span="10">
                    <a-input v-model:value="item.quantity" size="small" />
                  </a-col>
                </a-row>
                <a-row>
                  <a-col :span="5">批次号:</a-col>
                  <a-col :span="10">
                    <a-input v-model:value="item.goodsProperty1" size="small" />
                  </a-col>
                </a-row>
              </template>
            </a-list-item-meta>
          </a-list-item>
        </template>
      </a-list>
    </div>

    <div style="height: 49px"></div>
    <div class="tab-bar">
      <a-button @click="reset" type="primary" class="btn_4"> 重置 </a-button>
      <a-button @click="createIn" type="primary" class="btn_4"> 下发任务 </a-button>
    </div>
  </div>
</template>

<script lang="ts">
  import { defineComponent, ref, reactive } from 'vue';
  import { ScanOutlined, TableOutlined } from '@ant-design/icons-vue';
  import { CloseCircleOutlined } from '@ant-design/icons-vue';
  import {
    pageBoxDetailsByCode,
    getTableListAsync2,
    createHotFlipEmptyBoxToUpperBigConveyor,
    DataItem,
  } from './Incell';
  import {
    CreateStorageBoxDto,
    CreateStockTaskDto,
    PagingGoodsListInput,
  } from '/@/services/ServiceProxies';
  import { BasicTable, TableAction } from '/@/components/Table';

  export default defineComponent({
    name: 'HotFlipperEmptyReturnConveyor',
    components: {
      ScanOutlined,
      BasicTable,
      TableAction,
      TableOutlined,
      CloseCircleOutlined,
    },
    setup() {
      const defaultCellCode = '91-8-1';
      let scell = ref<string>(defaultCellCode);
      let good = ref<string>('');
      let planCode = ref<string>('');
      let storageBoxBarcode = ref<string>('');
      let tableDataSource = reactive<DataItem[]>([]);
      let tempBoxCode = '';
      let errormsg = ref<string>('');
      let errormsg2 = ref<string>('');
      const value = ref<string | undefined>(undefined);
      const options = reactive<DataItem[]>([]);

      function reset() {
        scell.value = defaultCellCode;
        planCode.value = '';
        good.value = '';
        storageBoxBarcode.value = '';
        tempBoxCode = '';
        tableDataSource.length = 0;
        errormsg.value = '';
        errormsg2.value = '';
      }

      async function scanStorageBoxBarcode() {
        if (storageBoxBarcode.value !== '') {
          if (storageBoxBarcode.value == tempBoxCode) {
            return;
          }
          tempBoxCode = storageBoxBarcode.value;
          let boxparams: CreateStorageBoxDto = new CreateStorageBoxDto();
          boxparams.storageBoxBarcode = storageBoxBarcode.value;

          await pageBoxDetailsByCode(boxparams)
            .then((result) => {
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
              });
              errormsg.value = '扫码成功';
            })
            .catch((response) => {
              errormsg.value = response.error.message;
            });
        }
      }

      async function createIn() {
        if (storageBoxBarcode.value == '') {
          errormsg.value = '容器条码为空';
          return;
        }
        if (scell.value == '') {
          errormsg2.value = '起点库位为空';
          return;
        }
        if (tableDataSource.length > 0) {
          errormsg.value = '容器不为空,请使用组盘入库';
          return;
        }
        let bindBoxData: CreateStockTaskDto = new CreateStockTaskDto();
        bindBoxData.stockBarcode = storageBoxBarcode.value;
        bindBoxData.startCellCode = scell.value;

        await createHotFlipEmptyBoxToUpperBigConveyor(bindBoxData)
          .then(() => {
            errormsg.value = '热翻空箱入大输送线上层任务已创建';
            reset();
          })
          .catch((response) => {
            errormsg.value = '创建任务失败:' + response.error.message;
          });
      }

      function handleChange(value: string) {
        console.log(value);
      }
      function select(value) {
        good.value = value;
      }
      async function search(inputValue) {
        let params = new PagingGoodsListInput();
        params.pageIndex = 1;
        params.pageSize = 10;
        params.goodsSpec = inputValue;
        options.length = 0;
        await getTableListAsync2(params).then((result) => {
          for (let index = 0; index < result.items.length; index++) {
            let goodss = new DataItem();
            goodss.goodsName = result.items[index].goodsName;
            goodss.goodsId = result.items[index].id;
            goodss.goodsCode = result.items[index].goodsCode;
            goodss.goodsSpec = result.items[index].goodsSpec;
            options.push(goodss);
          }
        });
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
        createIn,
        errormsg,
        errormsg2,
        scanStorageBoxBarcode,
        options,
        handleChange,
        select,
        value,
        search,
        focusFn,
      };
    },
  });
</script>
<style scoped>
  .btn_4 {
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
