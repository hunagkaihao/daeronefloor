<template>
  <div class="components-input-demo-presuffix">
    <a-page-header
      style="border: 1px solid rgb(235, 237, 240)"
      title="检后下架"
      @back="() => $router.replace('/mobilehome')"
    >
      <template #extra>
        <a-space>
          <close-circle-outlined @click="handleLoginOut" style="font-size: 24px" />
        </a-space>
      </template>
    </a-page-header>
    <a-input
      v-model:value="testOrderNo"
      placeholder="扫描检后流转单/上架码"
      @keyup.enter="scanTestOrderNo"
    >
      <template #prefix>
        <scan-outlined />
      </template>
      <!-- <template #suffix>
        <a-tooltip title="Extra information">
          <scan-outlined style="color: rgba(0, 0, 0, 0.45)" />
        </a-tooltip>
      </template> -->
    </a-input>
    <a-row>
      <a-clo>
        <span>当前流转单号:</span>
      </a-clo>
      <a-clo>
        <span>{{ testOrderNoTmp }}</span>
      </a-clo>
    </a-row>
    <a-row>
      <a-clo>
        <span>料架条码:</span>
      </a-clo>
      <a-clo>
        <span>{{ shelfNo }}</span>
      </a-clo>
    </a-row>
    <a-row>
      <a-clo>
        <span>检验科室:</span>
      </a-clo>
      <a-clo>
        <span>{{ testDepartment }}</span>
      </a-clo>
    </a-row>
    <!-- <a-row>
      <a-clo>
        <span>检验日期:</span>
      </a-clo>
      <a-clo>
        <span></span>
      </a-clo>
    </a-row> -->
    <a-row>
      <a-clo>
        <span>创建日期:</span>
      </a-clo>
      <a-clo>
        <span>{{ ctreateDate }}</span>
      </a-clo>
    </a-row>
    <a-input v-model:value="boxCode" placeholder="扫描料箱条码" @keyup.enter="scanBoxCode">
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
      <a-button @click="offShelf" preIcon="ant-design:plus-circle-outlined" type="primary">
        {{ t('绑定料箱') }}
      </a-button>
      <a-button @click="reset" preIcon="ant-design:plus-circle-outlined" type="primary">
        {{ t('重置数据') }}
      </a-button>
      <a-button @click="backHome" preIcon="ant-design:plus-circle-outlined" type="primary">
        {{ t('返回主页') }}
      </a-button>
    </a-row>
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
    searchFormSchema,
    offShelfAfterTestAsync,
    tableData,
    getTableListAsync,
    getByBoxCodeAsync,
  } from './offShelfAfterTest';
  import { PutShelfBeforeTestInput } from '/@/services/ServiceProxies';
  import { useUserStore } from '/@/store/modules/user';
  import { message } from 'ant-design-vue';
  export default defineComponent({
    name: 'OffShelfBeforeTest',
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
      let shelfNo = ref<string>('');
      let boxCode = ref<string>('');
      let testOrderNo = ref<string>('');
      let testOrderNoTmp = ref<string>('');
      let destination = ref<string>('');
      let ctreateDate = ref<string>('');
      let testDepartment = ref<string>('');
      // table配置
      const [registerTable, { reload, getRawDataSource }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
        },
        api: getPageDetaiTableListAsync,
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

      async function getPageDetaiTableListAsync(params) {
        if (testOrderNo.value == '') {
          return [];
        }
        params.testAfterOrderNO = testOrderNo.value;
        return await getTableListAsync(params);
      }

      // const goHome = async () => {
      //   await router.replace(PageEnum.BASE_MOBILEHOME);
      // };
      function handleLoginOut() {
        userStore.mobilelogout(true);
      }

      async function offShelf(params) {
        if (testOrderNoTmp.value == '') {
          message.warn(t('流转单号为空'));
          return;
        }
        if (boxCode.value == '') {
          message.warn(t('料箱条码为空'));
          return;
        }
        params.storageBoxCode = shelfNo.value;
        params.testAfterOrderNO = testOrderNoTmp.value;
        params.newBoxCode = boxCode.value;
        params.cellCode = '140101';
        await offShelfAfterTestAsync(params).then(() => {
          message.success(t('检后下架成功'));
          reload();
        });
      }

      function reset() {
        testOrderNo.value = '';
        boxCode.value = '';
      }
      function backHome() {
        router.replace('/mobilehome');
      }

      async function scanBoxCode(params) {
        params.storageBoxBarcode = boxCode.value;
        await getByBoxCodeAsync(params);
      }

      function scanTestOrderNo() {
        // console.log(shelfno);
        // alert(testOrderNo.value);
        reload();
        setTimeout(() => {
          let tableData = getRawDataSource<any>();
          console.log(tableData);
          if (tableData == undefined || tableData.totalCount == 0) {
            // tabName2.value = '已上架(0)';
            console.log('===');
            testOrderNoTmp.value = '';
            shelfNo.value = '';
            testDepartment.value = '';
            ctreateDate.value = '';
          } else {
            testOrderNoTmp.value = tableData.items[0].testAfterOrderNO;
            shelfNo.value = tableData.items[0].storageBoxBarcode;
            testDepartment.value = tableData.items[0].testDepartment;
            ctreateDate.value = tableData.items[0].creationTime.format('YYYY-MM-DD HH:mm:ss');
            // testOrderNoTmp.value = tableData.items[0].storageBoxBarcode;
          }
        }, 1500);
      }

      return {
        registerTable,
        t,
        handleDelete,
        reload,
        handleLoginOut,
        shelfNo,
        boxCode,
        testOrderNo,
        testOrderNoTmp,
        destination,
        ctreateDate,
        testDepartment,
        offShelf,
        reset,
        scanTestOrderNo,
        scanBoxCode,
        backHome,
      };
    },
  });
</script>
