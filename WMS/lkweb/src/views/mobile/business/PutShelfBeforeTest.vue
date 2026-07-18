<template>
  <div class="components-input-demo-presuffix">
    <a-page-header
      style="border: 1px solid rgb(235, 237, 240)"
      title="检前上架"
      @back="() => $router.replace('/mobilehome')"
    >
      <template #extra>
        <a-space>
          <close-circle-outlined @click="handleLoginOut" style="font-size: 24px" />
        </a-space>
      </template>
    </a-page-header>
    <a-input v-model:value="shelfno" placeholder="扫描料架" @keyup.enter="scanShelfNo">
      <template #prefix>
        <scan-outlined />
      </template>
      <!-- <template #suffix>
        <a-tooltip title="Extra information">
          <scan-outlined style="color: rgba(0, 0, 0, 0.45)" />
        </a-tooltip>
      </template> -->
    </a-input>
    <!-- <br /> -->
    <a-tabs v-model:activeKey="activeKey">
      <a-tab-pane key="1" tab="待上架">
        <a-input
          v-model:value="testOrderNo"
          placeholder="扫描检前流转单"
          @keyup.enter="scanTestOrderNo"
        >
          <template #prefix>
            <scan-outlined />
          </template>
        </a-input>
        <a-row style="height: 550px">
          <BasicTable @register="registerTable" size="small">
            <template #action="{ record }">
              <TableAction
                :actions="[
                  {
                    icon: 'ant-design:delete-outlined',
                    //label: t('common.delText'),
                    onClick: handleDelete.bind(null, record),
                  },
                ]"
              />
            </template>
          </BasicTable>
        </a-row>
        <a-row>
          <a-button @click="putShelf" preIcon="ant-design:plus-circle-outlined" type="primary">
            {{ t('绑定料架') }}
          </a-button>
          <a-button @click="reset" preIcon="ant-design:plus-circle-outlined" type="primary">
            {{ t('重置数据') }}
          </a-button>
          <a-button @click="backHome" preIcon="ant-design:plus-circle-outlined" type="primary">
            {{ t('返回主页') }}
          </a-button>
        </a-row>
      </a-tab-pane>
      <a-tab-pane key="2" :tab="tabName2" force-render>
        <a-row style="height: 550px">
          <BasicTable @register="registerFinishTable" size="small">
            <template #action="{ record }">
              <TableAction
                :actions="[
                  {
                    icon: 'ant-design:delete-outlined',
                    //label: t('common.delText'),
                    onClick: handleDeleteFinishTable.bind(null, record),
                  },
                ]"
              />
            </template>
          </BasicTable>
        </a-row>
      </a-tab-pane>
    </a-tabs>
  </div>
</template>
<script lang="ts">
  import { computed } from 'vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { defineComponent, ref } from 'vue';
  import { AlertFilled, ScanOutlined } from '@ant-design/icons-vue';
  import { BasicTable, useTable, TableAction } from '/@/components/Table';
  import { CloseCircleOutlined } from '@ant-design/icons-vue';
  import { useGlobSetting } from '/@/hooks/setting';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { useDesign } from '/@/hooks/web/useDesign';
  import { useLocaleStore } from '/@/store/modules/locale';
  import { router } from '/@/router';
  import {
    tableColumns,
    finishTableColumns,
    searchFormSchema,
    putShelfBeforeTestAsync,
    // getCustomTableListAsync,
    getTestBeforeTableListAsync,
    tableData,
    getTableListAsync,
    deleteStorageBoxDetailAsync,
  } from './putShelfBeforeTest';
  import { PutShelfBeforeTestInput } from '/@/services/ServiceProxies';
  import { useUserStore } from '/@/store/modules/user';
  import { message } from 'ant-design-vue';
  export default defineComponent({
    name: 'PutShelfBeforeTest',
    components: {
      ScanOutlined,
      BasicTable,
      TableAction,
      CloseCircleOutlined,
    },
    setup() {
      const { createConfirm } = useMessage();
      const { t } = useI18n();
      const userStore = useUserStore();
      let shelfno = ref<string>('');
      let testOrderNo = ref<string>('');
      let activeKey = ref<string>('1');
      let tabName2 = ref<string>('已上架(0)');
      const test = () => {
        alert(1);
      };
      // table配置
      const [registerTable, { reload, getRawDataSource }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
        },
        api: getCustomTableList,
        showTableSetting: false,
        useSearchForm: false,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        //rowKey: 'index', //设置选择项的key
        // rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 450,
        actionColumn: {
          width: 80,
          title: t('common.action'),
          dataIndex: 'action',
          slots: {
            customRender: 'action',
          },
          fixed: 'right',
        },
      });
      // 删除用户
      const handleDelete = async (record: Recordable) => {
        let data = getRawDataSource<any>();
        // console.log(record);
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            // await deleteShelfAsync({ id: record.id, reload });
            let aaa = data.items as tableData[];
            let selectIndex = aaa.findIndex((f) => f.goodsCode == record.goodsCode);
            aaa.splice(selectIndex, 1);
            console.log(aaa);
            // deleteSelectRowByKey('12');
          },
        });
      };

      // table配置
      const [
        registerFinishTable,
        { reload: reloadFinish, getRawDataSource: getRawDataSourceFinish },
      ] = useTable({
        columns: finishTableColumns,
        api: getPageDetaiTableListAsync,
        showTableSetting: false,
        useSearchForm: false,
        bordered: true,
        //canResize: true,
        showIndexColumn: true,
        //rowKey: 'index', //设置选择项的key
        // rowSelection: { type: 'checkbox' }, // 可尝试其它设置
        maxHeight: 450,
        actionColumn: {
          width: 80,
          title: t('common.action'),
          dataIndex: 'action',
          slots: {
            customRender: 'action',
          },
          fixed: 'right',
        },
      });

      async function getPageDetaiTableListAsync(params) {
        if (shelfno.value == '') {
          return [];
        }
        params.storageBoxCode = shelfno.value;
        return await getTableListAsync(params);
      }

      const handleDeleteFinishTable = async (record: Recordable) => {
        let msg = t('common.askDelete');
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: msg,
          onOk: async () => {
            await deleteStorageBoxDetailAsync({
              id: record.id,
              storageBoxCode: record.storageBoxBarcode,
              reloadFinish,
            });
          },
        });
      };
      // const goHome = async () => {
      //   await router.replace(PageEnum.BASE_MOBILEHOME);
      // };
      function handleLoginOut() {
        userStore.mobilelogout(true);
      }

      async function putShelf() {
        if (shelfno.value == '') {
          message.warn(t('料架数据为空'));
          return;
        }
        let tableTotalData = await getRawDataSource<any>();
        if (tableTotalData == undefined) {
          message.warn(t('检前流转单数据为空'));
          return;
        }
        let tableDatas: PutShelfBeforeTestInput[] = [];
        tableDatas = tableTotalData.items as PutShelfBeforeTestInput[];
        for (let index = 0; index < tableDatas.length; index++) {
          tableDatas[index].storageBoxBarCode = shelfno.value;
        }
        // console.log('=======');
        // console.log(tableDatas[0].storageBoxBarCode);
        // console.log(tableDatas);
        // let inputdatas: PutShelfBeforeTestInput[] = [];
        await putShelfBeforeTestAsync(tableDatas).then(() => {
          message.success(t('上架成功'));
        });
      }

      function reset() {
        testOrderNo.value = '';
        shelfno.value = '';
        // console.log(shelfno);
      }
      function backHome() {
        router.replace('/mobilehome');
      }

      async function scanShelfNo() {
        // console.log(shelfno);
        // alert(shelfno.value);
        await reloadFinish();
        setTimeout(() => {
          let finishTableData = getRawDataSourceFinish<any>();
          console.log(finishTableData);
          if (finishTableData == undefined) {
            tabName2.value = '已上架(0)';
          } else {
            tabName2.value = '已上架(' + finishTableData.totalCount + ')';
          }
        }, 1500);
      }

      function scanTestOrderNo() {
        // console.log(shelfno);
        // alert(testOrderNo.value);
        reload();
      }

      async function getCustomTableList(params) {
        if (testOrderNo.value == '111') {
          params.testBeforeOrderNO = testOrderNo.value;
          return await getTestBeforeTableListAsync(params);
        }
      }
      return {
        test,
        registerTable,
        registerFinishTable,
        t,
        handleDelete,
        handleDeleteFinishTable,
        reload,
        reloadFinish,
        handleLoginOut,
        shelfno,
        testOrderNo,
        activeKey,
        tabName2,
        putShelf,
        reset,
        scanShelfNo,
        scanTestOrderNo,
        backHome,
      };
    },
  });
</script>
