<template>
  <div class="stock-location-page">
    <div class="stock-location-toolbar">
      <div class="stock-location-toolbar__title">滑道点位管理</div>
      <a-space>
        <a-button
          preIcon="ant-design:undo-outlined"
          type="primary"
          :loading="resetAllLoading"
          @click="handleResetAll"
        >
          一键复位
        </a-button>
        <a-button preIcon="ant-design:reload-outlined" type="primary" :loading="loading" @click="reload">
          {{ t('common.redo') }}
        </a-button>
      </a-space>
    </div>

    <a-table
      size="small"
      :columns="locationColumns"
      :data-source="list"
      :loading="loading"
      :pagination="false"
      row-key="id"
      bordered
      class="stock-location-table"
      :locale="{ emptyText: '暂无滑道点位数据' }"
    />

    <div class="stock-location-section stock-location-section--tasks">
      <div class="stock-location-section__head">
        <div>
          <div class="stock-location-section__title">滑道任务管理</div>
     
        </div>
        <a-space>
          <a-button
            preIcon="ant-design:thunderbolt-outlined"
            type="primary"
            :loading="batchLane3Loading"
            @click="handleBatchCreate('3')"
          >
            滑道3一键下发任务
          </a-button>
          <a-button
            preIcon="ant-design:thunderbolt-outlined"
            type="primary"
            :loading="batchLane4Loading"
            @click="handleBatchCreate('4')"
          >
            滑道4一键下发任务
          </a-button>
        </a-space>
      </div>
      <a-table
        size="small"
        :columns="taskColumns"
        :data-source="taskList"
        :loading="tasksLoading"
        :pagination="false"
        row-key="id"
        bordered
        class="stock-location-task-table"
      />
    </div>
  </div>
</template>

<script lang="ts">
  import { defineComponent, h, onMounted, onUnmounted, ref, computed } from 'vue';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { useMessage } from '/@/hooks/web/useMessage';
  import { message, Button } from 'ant-design-vue';
  import {
    StockLocationDto,
    LocationTaskDto,
    fetchStockLocationList,
    fetchIncompleteLocationTasks,
    cancelEcsRcsTask,
    createSlideTask,
    createLaneBatchTasks,
    ecsCommandSucceeded,
    ecsCommandMessage,
    confirmStockLocationHave,
    resetStockLocationByCode,
    resetAllStockLocations,
    formatStockLocationStatus,
    formatStockRunStatus,
  } from './StockLocation';

  const COLOR_OK = '#52c41a';
  const COLOR_BAD = '#ff4d4f';

  /** 允许状态：接口值为 Enable/enable 或展示文案为「空闲」时为绿色 */
  function allowStatusTextColor(runStatus: string | undefined) {
    const s = String(runStatus ?? '');
    if (s === 'Enable' || s.toLowerCase() === 'enable') return COLOR_OK;
    if (formatStockRunStatus(s) === '空闲') return COLOR_OK;
    return COLOR_BAD;
  }

  /** 货位状态：NoHave 或展示为「无货」时为绿色 */
  function locationStatusTextColor(locationStatus: string | undefined) {
    const s = locationStatus ?? '';
    if (s === 'NoHave') return COLOR_OK;
    if (formatStockLocationStatus(s) === '无货') return COLOR_OK;
    return COLOR_BAD;
  }

  export default defineComponent({
    name: 'StockLocation',
    props: {
      /** 移动端 /mobileSlideTask：列名收窄、任务表隐藏任务编码 */
      compactMobile: {
        type: Boolean,
        default: false,
      },
    },
    setup(props) {
      const { t } = useI18n();
      const { createConfirm } = useMessage();
      const list = ref<StockLocationDto[]>([]);
      const taskList = ref<LocationTaskDto[]>([]);
      const loading = ref(false);
      const tasksLoading = ref(false);
      const resetAllLoading = ref(false);
      const batchLane3Loading = ref(false);
      const batchLane4Loading = ref(false);

      async function reload() {
        loading.value = true;
        tasksLoading.value = true;
        try {
          const [locations, tasks] = await Promise.all([
            fetchStockLocationList(),
            fetchIncompleteLocationTasks(),
          ]);
          list.value = locations;
          taskList.value = tasks;
        } catch (e: any) {
          message.error(e?.message || e?.toString?.() || '加载失败');
          list.value = [];
          taskList.value = [];
        } finally {
          loading.value = false;
          tasksLoading.value = false;
        }
      }

      let pollTimer: number | null = null;

      /** 静默轮询：任务状态由后台任务异步推进（待下发→执行中→完成），定时刷新以实时展示 */
      async function pollRefresh() {
        try {
          const [locations, tasks] = await Promise.all([
            fetchStockLocationList(),
            fetchIncompleteLocationTasks(),
          ]);
          list.value = locations;
          taskList.value = tasks;
        } catch (e: any) {
          // 轮询失败静默忽略，等待下次轮询
        }
      }

      function handleConfirmHave(record: StockLocationDto) {
        const code = record?.locationCode as string;
        if (!code) {
          message.error('缺少点位编码');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: `确定要标记点位「${code}」为有货吗？`,
          onOk: async () => {
            try {
              const res = await confirmStockLocationHave(code);
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || '已确认有货');
                await reload();
              } else {
                message.error(ecsCommandMessage(res) || '确认失败');
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || '确认请求失败');
            }
          },
        });
      }

      function handleCreateTask(record: StockLocationDto) {
        const code = record?.locationCode as string;
        if (!code) {
          message.error('缺少点位编码');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: `确定为点位「${code}」创建搬运任务吗？`,
          onOk: async () => {
            try {
              const res = await createSlideTask(code);
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || '任务创建成功');
                await reload();
              } else {
                message.error(ecsCommandMessage(res) || '任务创建失败');
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || '任务创建请求失败');
            }
          },
        });
      }

      function handleBatchCreate(lane: string) {
        const laneName = lane === '3' ? '滑道3' : '滑道4';
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: `确定为${laneName}一键下发任务吗？将由外到内依次创建并下发搬运任务。`,
          onOk: async () => {
            if (lane === '3') {
              batchLane3Loading.value = true;
            } else {
              batchLane4Loading.value = true;
            }
            try {
              const res = await createLaneBatchTasks(lane);
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || `${laneName}任务已创建`);
                await reload();
              } else {
                message.error(ecsCommandMessage(res) || `${laneName}一键下发失败`);
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || `${laneName}一键下发请求失败`);
            } finally {
              batchLane3Loading.value = false;
              batchLane4Loading.value = false;
            }
          },
        });
      }

      function handleResetRow(record: StockLocationDto) {
        const code = record?.locationCode as string;
        if (!code) {
          message.error('缺少点位编码');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: `确定要复位点位「${code}」吗？`,
          onOk: async () => {
            try {
              const res = await resetStockLocationByCode(code);
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || '复位成功');
                await reload();
              } else {
                message.error(ecsCommandMessage(res) || '复位失败');
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || '复位请求失败');
            }
          },
        });
      }

      const locationColumns = computed(() => {
        const narrow = props.compactMobile;
        const remarkTitle = narrow ? '点位' : '备注';
        const wRemark = narrow ? 88 : 160;
        const wLoc = narrow ? 80 : 110;
        const wRun = narrow ? 80 : 110;
        const wAction = 180;
        return [
          {
            title: remarkTitle,
            dataIndex: 'remark',
            key: 'remark',
            ellipsis: true,
            width: wRemark,
            customRender: ({ text }: { text: string}) =>
              text || '|———|',
          },
          {
            title: '滑道点位',
            dataIndex: 'locationCode',
            key: 'locationCode',
            ellipsis: true,
            width: wLoc,
            customRender: ({ text }: { text: string }) =>
              text || '—',
          },
          {
            title: '货位状态',
            dataIndex: 'locationStatus',
            key: 'locationStatus',
            width: wLoc,
            customRender: ({ text }: { text: string }) =>
              h(
                'span',
                { style: { color: locationStatusTextColor(text) } },
                formatStockLocationStatus(text)
              ),
          },
          {
            title: '运行状态',
            dataIndex: 'runStatus',
            key: 'runStatus',
            width: wRun,
            customRender: ({ text }: { text: string }) =>
              h(
                'span',
                { style: { color: allowStatusTextColor(text) } },
                formatStockRunStatus(text)
              ),
          },
          {
            title: '操作',
            key: 'action',
            width: wAction,
            fixed: 'right' as const,
            customRender: ({ record }: { record: StockLocationDto }) => {
              const isLane = Number(record?.id) > 6;
              const actionButtons = [
                h(Button, { type: 'primary', size: 'small', onClick: () => handleResetRow(record) },
                  { default: () => '复位' }),
              ];
              if (isLane) {
                // 确认有货
                actionButtons.push(h(Button, { type: 'primary', size: 'small',
                    onClick: () => handleConfirmHave(record) }, { default: () => '确认有货' }));
                // 创建任务（沿用之前的决定：不再受 narrow 限制）
                actionButtons.push(h(Button, { type: 'primary', size: 'small',
                    disabled: record?.locationStatus !== 'Have',
                    onClick: () => handleCreateTask(record) }, { default: () => '创建任务' }));
              }

              return h('div', { style: { display: 'flex', gap: '6px' } }, actionButtons);
            },
          },
        ];
      });

      function handleCancelEcsTask(record: LocationTaskDto) {
        const taskCode = record?.taskCode;
        if (!taskCode) {
          message.error('缺少任务编码');
          return;
        }
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: `确定要取消滑道任务「${taskCode}」吗？`,
          onOk: async () => {
            try {
              const res = await cancelEcsRcsTask(taskCode);
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || '任务已取消');
                try {
                  taskList.value = await fetchIncompleteLocationTasks();
                } catch (e: any) {
                  message.warning(
                    (e?.message || '任务列表刷新失败') + '，请点顶部刷新重试'
                  );
                }
              } else {
                message.error(ecsCommandMessage(res) || '取消失败');
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || '取消请求失败');
            }
          },
        });
      }

      const taskColumns = computed(() => {
        const narrow = props.compactMobile;
        const wPoint = narrow ? 120 : 150;
        const wStatus = narrow ? 88 : 100;
        const wAction = narrow ? 96 : 108;
        const cols: Recordable[] = [];
        if (!narrow) {
          cols.push({
            title: '任务编码',
            dataIndex: 'taskCode',
            key: 'taskCode',
            ellipsis: true,
            width: 220,
          });
        }
        cols.push(
          {
            title: '起点',
            dataIndex: 'pointA',
            key: 'pointA',
            width: wPoint,
            ellipsis: true,
            customRender: ({ text, record }: { text: string; record: LocationTaskDto }) => {
              const code = text || record?.pointA || '';
              const loc = list.value.find((l) => l.locationCode === code);
              const remark = loc?.remark;
              return remark ? `${remark} (${code})` : code || '—';
            },
          },
          { title: '任务状态', dataIndex: 'taskStatus', key: 'taskStatus', width: wStatus },
          {
            title: '操作',
            key: 'action',
            width: wAction,
            fixed: 'right' as const,
            customRender: ({ record }: { record: LocationTaskDto }) =>
              h(
                Button,
                {
                  type: 'primary',
                  size: 'small',
                  onClick: () => handleCancelEcsTask(record),
                },
                { default: () => '任务取消' }
              ),
          }
        );
        return cols;
      });

      onMounted(() => {
        reload();
        pollTimer = window.setInterval(pollRefresh, 3000);
      });

      onUnmounted(() => {
        if (pollTimer !== null) {
          window.clearInterval(pollTimer);
          pollTimer = null;
        }
      });

      function handleResetAll() {
        createConfirm({
          iconType: 'warning',
          title: t('common.tip'),
          content: '确定要对全部滑道点位执行一键复位吗？',
          onOk: async () => {
            resetAllLoading.value = true;
            try {
              const res = await resetAllStockLocations();
              if (ecsCommandSucceeded(res)) {
                message.success(ecsCommandMessage(res) || '已全部复位');
                await reload();
              } else {
                message.error(ecsCommandMessage(res) || '一键复位失败');
              }
            } catch (e: any) {
              message.error(e?.message || e?.toString?.() || '一键复位请求失败');
            } finally {
              resetAllLoading.value = false;
            }
          },
        });
      }

      return {
        t,
        list,
        taskList,
        locationColumns,
        taskColumns,
        loading,
        tasksLoading,
        reload,
        handleResetAll,
        resetAllLoading,
        handleBatchCreate,
        batchLane3Loading,
        batchLane4Loading,
      };
    },
  });
</script>

<style scoped>
  .stock-location-page {
    box-sizing: border-box;
    padding: 20px 24px 28px;
    margin: 12px 16px 20px;
    min-height: calc(100vh - 120px);
    background: #fafafa;
    border-radius: 8px;
    border: 1px solid #f0f0f0;
  }

  .stock-location-toolbar {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    margin-bottom: 20px;
    padding-bottom: 16px;
    border-bottom: 1px solid #e8e8e8;
  }

  .stock-location-toolbar__title {
    font-size: 16px;
    font-weight: 600;
    color: rgba(0, 0, 0, 0.85);
  }

  .stock-location-table :deep(.ant-table) {
    background: #fff;
    border-radius: 8px;
  }

  .stock-location-section {
    margin-top: 28px;
    padding-top: 20px;
    border-top: 1px solid #e8e8e8;
  }

  .stock-location-section__head {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    margin-bottom: 14px;
  }

  .stock-location-section__title {
    font-size: 16px;
    font-weight: 600;
    color: rgba(0, 0, 0, 0.85);
  }

  .stock-location-section__hint {
    margin-top: 4px;
    font-size: 12px;
    color: #8c8c8c;
  }

  .stock-location-task-table :deep(.ant-table) {
    background: #fff;
    border-radius: 8px;
  }
</style>
