<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header title="热处理待转区备料" class="site-page-header" style="border: 1px solid rgb(235, 237, 240)"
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
          <a-input type="text" v-model:value="jobnumber" placeholder="扫描工号">
            <template #prefix>
              <scan-outlined />
            </template>
          </a-input>
        </div>
      </a-col>
    </a-row>



    <BasicTable @register="registerTable" >
      <template #toolbar>
        <a-button @click="createHCKMOut" preIcon="ant-design:swap-outlined" type="primary" style="margin-left: 10px"
          :disabled="false">
          {{ t('备料空满交换') }}
        </a-button>
        <a-button @click="createOut" preIcon="ant-design:plus-circle-outlined" type="primary" style="margin-left: 10px"  :disabled="false">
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
  createGoodsOut,
  getGoodsByCode,
  getCustomTableListForLailiao,
  createGoodsOutHotWait,
  createCTUTransfer,
  createHCKMTransfer,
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
    let outwarehouse = ref<string>('来料库');
    let inwarehouse = ref<string>('待热处理边库');
    let Processstatus = ref<string>('热处理')
    let tableDataSource = reactive<DataItem[]>([]);

    const { createConfirm } = useMessage();
    const { t } = useI18n();
    let goodsCodeNo = ref<string>('');
    let goodsName = ref<string>('');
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
      return await getCustomTableListForLailiao(params);
    }


    /**
     * 创建缓存备料快空满交换
     */
    async function createHCKMOut() {
      let b = getSelectRows() as StorageBoxDetailDto[]
      if (b.length == 0) {
        message.warning('请先选择物料');
        return;
      }
      
      // 获取容器编号
      const boxCode = b[0].storageBoxBarcode;
      if (!boxCode) {
        message.error('容器编号为空');
        return;
      }

      await createHCKMTransfer(boxCode).then(() => {
        message.success('创建缓存备料快空满交换成功');
        reload(); // 刷新列表
      }).catch((respose) => {
        message.error(respose.error.message);
      });
      clearSelectedRowKeys();
    }

    /**
     * 创建CTU移库任务
     */

    async function createOut() {
      let b = getSelectRows() as StorageBoxDetailDto[]
      if (b.length == 0) {
        message.warning('请先选择物料');
        return;
      }
      
      // 获取容器编号
      const boxCode = b[0].storageBoxBarcode;
      if (!boxCode) {
        message.error('容器编号为空');
        return;
      }

      await createCTUTransfer(boxCode).then(() => {
        message.success('创建移库任务成功');
        reload(); // 刷新列表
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
      // 不论扫入多长的码，都只截取后9位作为料码
      const rawCode = (QRcode.value || '').replace(/,/g, '').trim();
      if (!rawCode) {
        goodsName.value = "物料编号为空，无法正常识别"
        return
      }
      goodsCodeNo.value = rawCode.length >= 9 ? rawCode.slice(-9) : rawCode;
      
      let findGoods: GoodsInBox[] = [];
      await getGoodsByCode(goodsCodeNo.value).then((res) => {
        findGoods = res
      });
      if (findGoods == undefined || findGoods.length === 0) {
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
      registerTable,
      t,
      QRcode,
      reload,
      goodsCodeNo,
      goodsName,
      createOut,
      createHCKMOut,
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