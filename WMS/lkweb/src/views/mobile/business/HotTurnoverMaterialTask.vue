<template>
  <div class="components-input-demo-presuffix">
    <div class="components-page-header-demo-content">
      <a-page-header :title="pageHeaderTitle" class="site-page-header" style="border: 1px solid rgb(235, 237, 240)"
        @back="() => $router.replace('/mobilehome')">
        <template #extra>
          <a-space style="line-height: 32px;">
            <a-dropdown>
              <a class="ant-dropdown-link" @click.prevent>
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
    
    <!-- 料号检索功能 -->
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

    <BasicTable @register="registerTable">
      <template #toolbar>
        <a-button @click="addCallTask" preIcon="ant-design:plus-circle-outlined" type="primary" style="margin-left: 10px">
          {{ t('添加叫料任务') }}
        </a-button>
      </template>
    </BasicTable>

  </div>
</template>

<script lang="ts">
import { defineComponent, ref, computed, onMounted, reactive } from 'vue';
import { ScanOutlined } from '@ant-design/icons-vue';
import { message } from 'ant-design-vue';
import { CloseCircleOutlined, TableOutlined } from '@ant-design/icons-vue';
import { BasicTable, useTable, TableAction, FormSchema } from '/@/components/Table';
import { useI18n } from '/@/hooks/web/useI18n';
import { useRoute } from 'vue-router';

import {
  tableColumns,
  DataItem,
  getGoodsByCode,
  getCustomTableListForLailiao,
  getCustomTableListForLailiaoFifoWindow,
  hasEarlierBatchRowsNotSelected,
  getGroundPreCallCommittedMaterialContainerKeys,
  addPreCallTasks,
  addGroundCachePreCallTasks,
} from './outCell';
import {
  PickAssignDto,
  StorageBoxDetailDto,
  GoodsOutDto,
  GoodsInBox,
  CreatePreCallTaskDto,
} from '/@/services/ServiceProxies';

export default defineComponent({
  name: 'HotTurnoverMaterialTask',
  components: {
    ScanOutlined,
    BasicTable,
    TableAction,
    CloseCircleOutlined,
    TableOutlined,
  },
  setup() {
    const route = useRoute();
    const pageHeaderTitle = computed(
      () => (route.meta?.title as string) || '热翻斗备料任务下发',
    );
    const { t } = useI18n();
    let goodsCodeNo = ref<string>('');
    let goodsName = ref<string>('');
    let selectGoods = ref<string>('');
    let myExpandedRowKeys = ref<string[]>([]);
    let QRcode = ref<string>('')

    let innerData = reactive<PickAssignDto[][]>([]);
    let tableDataSource = reactive<DataItem[]>([]);

    const keyword = ref<string>('');
    function onSearch(value: string) {
      keyword.value = value;
    }

    // table配置 - 多选模式
    const [registerTable, { reload, setTableData, clearSelectedRowKeys, getSelectRows }] =
      useTable({
        columns: tableColumns,
        api: customGetTableListAsync,
        showTableSetting: false,
        bordered: true,
        canResize: false,
        showIndexColumn: false,
        rowKey: 'id', //设置选择项的key
        rowSelection: { type: 'checkbox' }, // 多选模式
        maxHeight: 450,
      });

    async function customGetTableListAsync(params) {
      clearSelectedRowKeys(); //解决刷新后数据不同步的问题
      console.log(params)
      params.GoodsCode = goodsCodeNo.value
      return await getCustomTableListForLailiao(params);
    }

    async function submitAddCallTasks(b: StorageBoxDetailDto[]) {
      const tasks: CreatePreCallTaskDto[] = b.map((item) => {
        const task = new CreatePreCallTaskDto();
        task.batchNo = item.goodsProperty1 || ''; // 批次号
        task.supplierMaterialName = item.goodsProperty2; // 供应商物料名称
        task.materialCode = item.goodsCode || ''; // 料号
        task.containerCode = item.storageBoxBarcode; // 容器编号
        task.cellCode = item.cellCode; // 库位
        task.weight = item.quantity || 0; // 重量
        task.remark = ''; // 备注
        return task;
      });

      const submitPreCallTasks =
        route.name === 'hotTurnoverMaterialTaskGround'
          ? addGroundCachePreCallTasks(tasks)
          : addPreCallTasks(tasks);

      await submitPreCallTasks
        .then(() => {
          message.success(`成功添加${tasks.length}条预叫料任务`);
          reload(); // 刷新列表
          clearSelectedRowKeys(); // 清空选择
        })
        .catch((response) => {
          message.error(response.error?.message || '添加预叫料任务失败');
        });
    }

    /**
     * 添加叫料任务
     */
    async function addCallTask() {
      const b = getSelectRows() as StorageBoxDetailDto[];
      if (b.length == 0) {
        message.warning('请先选择物料');
        return;
      }

      if (route.name === 'hotTurnoverMaterialTaskGround') {
        try {
          const [fifoRows, committedKeys] = await Promise.all([
            getCustomTableListForLailiaoFifoWindow(goodsCodeNo.value),
            getGroundPreCallCommittedMaterialContainerKeys(),
          ]);
          if (hasEarlierBatchRowsNotSelected(b, fifoRows, committedKeys)) {
            message.warning('请先处理更早批次。');
            return;
          }
        } catch (e: any) {
          message.error(e?.error?.message || e?.message || '校验更早批次失败，请稍后重试');
          return;
        }
      }

      await submitAddCallTasks(b);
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
      pageHeaderTitle,
      focusFn,
      scanGood,
      registerTable,
      t,
      QRcode,
      reload,
      goodsCodeNo,
      goodsName,
      addCallTask,
      reset,
      onSearch,
      selectGoods,
      tableDataSource,
      innerData,
      myExpandedRowKeys,
      getSelectRows,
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

