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

    <BasicTable @register="registerTable">
    </BasicTable>

  </div>
</template>

<script lang="ts">
import { defineComponent, h, computed } from 'vue';
import { useRoute } from 'vue-router';
import { Modal, message } from 'ant-design-vue';
import { BasicTable, useTable } from '/@/components/Table';
import { useI18n } from '/@/hooks/web/useI18n';
import { BasicColumn } from '/@/components/Table';
import moment from 'moment';
import {
  getUncompletedPreCallTasks,
  getUncompletedGroundPreCallTasks,
  deletePreCallTaskGround,
} from './outCell';
import {
  PagingUncompletedPreCallTaskInput,
} from '/@/services/ServiceProxies';

export default defineComponent({
  name: 'PreCallTaskList',
  components: {
    BasicTable,
  },
  setup() {
    const route = useRoute();
    const pageHeaderTitle = computed(
      () => (route.meta?.title as string) || '热翻斗备料任务查看',
    );
    const { t } = useI18n();

    // 定义表格列
    const tableColumns: BasicColumn[] = [
      {
        title: t('批次号'),
        dataIndex: 'batchNo',
        width: 100,
      },
      {
        title: t('供应商'),
        dataIndex: 'supplierMaterialName',
        width: 120,
      },
      {
        title: t('料号'),
        dataIndex: 'materialCode',
        width: 100,
      },
      {
        title: t('容器编号'),
        dataIndex: 'containerCode',
        width: 100,
      },
      {
        title: t('库位'),
        dataIndex: 'cellCode',
        width: 80,
      },
      {
        title: t('重量'),
        dataIndex: 'weight',
        width: 80,
      },
      {
        title: t('任务状态'),
        dataIndex: 'taskStatus',
        width: 100,
        customRender: ({ text }) => {
          if (text === 0) return '待执行';
          if (text === 1) {
            return h('span', { style: { color: 'red' } }, '执行中');
          }
          if (text === 2) return '已完成';
          return '未知';
        },
      },
      {
        title: t('创建时间'),
        dataIndex: 'creationTime',
        width: 160,
        customRender: ({ text }) => {
          return moment(text).format('YYYY-MM-DD HH:mm:ss');
        },
      },
      {
        title: t('操作'),
        key: 'action',
        width: 80,
        fixed: 'right',
        customRender: ({ record }) => {
          return h('a', {
            style: { color: 'red', cursor: 'pointer' },
            onClick: () => handleDelete(record),
          }, '删除');
        },
      },
    ];

    // table配置 - 单选模式，按创建时间从早到晚排序
    const [registerTable, { reload, getSelectRows, clearSelectedRowKeys }] = useTable({
      columns: tableColumns,
      api: customGetTableListAsync,
      showTableSetting: false,
      bordered: true,
      canResize: false,
      showIndexColumn: true, // 显示序号列
      indexColumnProps: { width: 60 }, // 序号列宽度
      rowKey: 'id',
      rowSelection: { type: 'radio' }, // 单选模式
      maxHeight: 500,
    });

    /** 删除任务 */
    async function handleDelete(record: any) {
      Modal.confirm({
        title: '确认删除',
        content: `确定要删除任务「${record.containerCode || ''}」吗？此操作将同时删除 precalltaskground 中对应的库位数据。`,
        okText: '确认删除',
        okType: 'danger',
        cancelText: '取消',
        onOk: async () => {
          try {
            await deletePreCallTaskGround(record.id);
            message.success('删除成功');
            reload();
          } catch (e: any) {
            message.error(e?.error?.message || e?.message || '删除失败');
          }
        },
      });
    }

    async function customGetTableListAsync(params) {
      clearSelectedRowKeys(); //解决刷新后数据不同步的问题
      const input = new PagingUncompletedPreCallTaskInput();
      input.pageIndex = params.pageIndex;
      input.pageSize = params.pageSize;
      const fetchList =
        route.name === 'preCallTaskListGround'
          ? getUncompletedGroundPreCallTasks
          : getUncompletedPreCallTasks;
      const result = await fetchList(input);
      // 按id正向排序（从小到大）
      if (result.items && result.items.length > 0) {
        result.items.sort((a, b) => {
          const idA = a.id || 0;
          const idB = b.id || 0;
          return idA - idB; // id小的在前，大的在后
        });
      }
      return {
        items: result.items || [],
        totalCount: result.totalCount || 0,
      };
    }

    return {
      pageHeaderTitle,
      registerTable,
      t,
      reload,
      getSelectRows,
      handleDelete,
    };
  },
});
</script>
<style scoped>
.htext {
  text-align: center;
  line-height: 30px;
}
</style>

