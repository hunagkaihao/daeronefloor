<template>
  <div>
    <el-tabs type="border-card" v-model="activeTab">

      <el-tab-pane label="入库单据" name="one">

        <h1 style="text-align: center;">入库信息</h1>
        <hr/>
        <div class="asn-toolbar">
          <el-form :inline="true" class="asn-sync-form" @submit.prevent>
            <el-form-item label="入库单号(同步)">
              <el-input
                v-model="asnSyncCcode"
                placeholder="提交同步用单号"
                clearable
                style="width: 220px"
              />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :loading="asnSyncSubmitting" @click="submitCode">
                提交单据
              </el-button>
            </el-form-item>
          </el-form>
          <el-divider class="asn-section-divider" />
          <el-form :inline="true" class="asn-query-form" @submit.prevent>
            <el-form-item label="入库单号">
              <el-input v-model="asnQuery.ccode" clearable style="width: 140px" />
            </el-form-item>
            <el-form-item label="订单号">
              <el-input v-model="asnQuery.cOrderCode" clearable style="width: 140px" />
            </el-form-item>
            <el-form-item label="存货编码">
              <el-input v-model="asnQuery.cInvCode" clearable style="width: 140px" />
            </el-form-item>
            <el-form-item label="存货名称">
              <el-input v-model="asnQuery.cInvName" clearable style="width: 160px" />
            </el-form-item>
            <el-form-item label="批次">
              <el-input v-model="asnQuery.cBatch" clearable style="width: 140px" />
            </el-form-item>
            <el-form-item label="任务状态">
              <el-select
                v-model="asnQuery.status"
                placeholder="全部"
                clearable
                style="width: 130px"
              >
                <el-option label="创建" value="创建" />
                <el-option label="入库中" value="入库中" />
                <el-option label="已完成" value="已完成" />
              </el-select>
            </el-form-item>
            <el-form-item label="开始时间">
              <el-date-picker
                v-model="asnQuery.startTime"
                type="datetime"
                placeholder="开始时间"
                style="width: 190px"
                clearable
                value-format="x"
              />
            </el-form-item>
            <el-form-item label="结束时间">
              <el-date-picker
                v-model="asnQuery.endTime"
                type="datetime"
                placeholder="结束时间"
                style="width: 190px"
                clearable
                value-format="x"
              />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :loading="asnTableLoading" @click="searchPuAsnList">查询</el-button>
              <el-button @click="resetAsnQuery">重置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <el-table :data="asntableData" border style="width: 100%" v-loading="asnTableLoading">
          <el-table-column header-align="center" prop="ccode" label="入库单号" min-width="130" />
          <el-table-column header-align="center" prop="cOrderCode" label="订单号" min-width="140" />
          <el-table-column header-align="center" prop="cInvCode" label="存货编码" width="120" />
          <el-table-column header-align="center" prop="cInvName" label="存货名称" min-width="160" show-overflow-tooltip />
          <el-table-column header-align="center" prop="cBatch" label="批次" width="120" />
          <el-table-column header-align="center" prop="ipoQuantity" label="订单数量" width="100" />
          <el-table-column header-align="center" prop="overQuantity" label="已收数量" width="100" />
          <el-table-column header-align="center" prop="rowTime" label="时间" width="170" />
          <el-table-column header-align="center" prop="status" label="状态" width="100" />
        </el-table>
        <el-pagination
          class="asn-pagination"
          @size-change="handleAsnSizeChange"
          @current-change="handleAsnCurrentChange"
          :current-page="asnCurrentPage"
          :page-sizes="[10, 20, 50, 100]"
          :page-size="asnPageSize"
          layout="total, sizes, prev, pager, next, jumper"
          :total="asnTotal"
        />
      </el-tab-pane>

      <el-tab-pane label="供应商取料箱" name="supplierOutBox">
        <div class="supplier-outbox-page">
          <el-card class="outbox-section" shadow="never">
            <template #header>
              <span class="outbox-section-title">创建出箱任务</span>
             
            </template>
            <el-form :inline="true" class="outbox-form" @submit.prevent>
              <el-form-item label="供应商代码">
                <el-input
                  v-model="outBoxForm.supplierCode"
                  placeholder="必填"
                  clearable
                  style="width: 220px"
                />
              </el-form-item>
              <el-form-item label="箱数">
                <div class="outbox-submit-row">
                  <el-button
                    class="outbox-step-btn"
                    type="default"
                    @click="decrementOutBoxCount"
                  >

                    −
                  </el-button>
                  <el-input
                    v-model="outBoxForm.boxCount"
                    class="outbox-count-input"
                    placeholder="箱数"
                    @blur="normalizeOutBoxCount"
                  />
                  <el-button
                    class="outbox-step-btn"
                    type="default"
                    @click="incrementOutBoxCount"
                  >
                    +
                  </el-button>
                  <el-button type="primary" :loading="outBoxSubmitting" @click="submitAddOutBoxTasks">
                    提交
                  </el-button>
                </div>
              </el-form-item>
            </el-form>
          </el-card>

          <el-card class="outbox-section" shadow="never">
            <template #header>
              <div class="outbox-table-header">
                <span class="outbox-section-title">待处理任务的料箱记录</span>
             
                <el-button type="default" size="small" @click="fetchPendingBoxRecords">立即刷新</el-button>
              </div>
            </template>
            <el-table :data="pendingBoxRecords" border style="width: 100%" v-loading="pendingBoxLoading">
              <el-table-column prop="supplierCode" label="供应商代码" width="120" />
              <el-table-column prop="boxNumber" label="空箱编号" width="120" />
              <el-table-column prop="req_robot" label="时间" min-width="180" />
            </el-table>
          </el-card>
        </div>
      </el-tab-pane>

      <el-tab-pane label="取箱历史记录" name="third">

        <el-row>


          <h1 style="text-align: left; font-size: 20px;">历史记录表</h1>
          <el-table :data="tableData" border style="width: 100%">
            <el-table-column prop="supplierCode" label="供应商代码" width="100"></el-table-column>
            <el-table-column prop="boxNumber" label="空箱编号" width="100"></el-table-column>
            <el-table-column prop="req_robot" label="取箱日期" width="300"></el-table-column>
          </el-table>

          <el-pagination @size-change="handleSizeChange" @current-change="handleCurrentChange"
            :current-page="currentPage" :page-sizes="[10, 20, 30, 50]" :page-size="pageSize"
            layout="total, sizes, prev, pager, next, jumper" :total="total"></el-pagination>

        </el-row>



      </el-tab-pane>

      <el-tab-pane label="监控设备" name="Four">
        <div class="monitor-container">
          <h1 class="monitor-title">监控设备</h1>
          <el-row :gutter="20" class="monitor-grid">
            <el-col :xs="24" :sm="12" :md="8" :lg="8" v-for="station in monitorStations" :key="station.name" class="station-col">
              <el-card class="station-card" shadow="hover">
                <div slot="header" class="station-header">
                  <span class="station-name">{{ station.name }}</span>
                </div>
                <div class="station-content">
                  <div class="info-row">
                    <span class="info-label">当前步骤：</span>
                    <span class="info-value">{{ station.stepName }}</span>
                  </div>
                  <div class="info-row">
                    <span class="info-label">站点信息：</span>
                    <span class="info-value">{{ station.stepInfo }}</span>
                  </div>
                  <div class="code-row">
                    <div class="code-item">
                      <span class="code-label">左边码</span>
                      <span class="code-value">{{ station.leftCode }}</span>
                    </div>
                    <div class="code-item">
                      <span class="code-label">右边码</span>
                      <span class="code-value">{{ station.rightCode }}</span>
                    </div>
                  </div>
                  <el-button class="force-scan-btn" v-if="station.code" type="warning" size="mini"
                    :loading="forceScanLoading" @click="forceScan(station.code)">强制扫码</el-button>
                </div>
              </el-card>
            </el-col>
          </el-row>
        </div>
      </el-tab-pane>

    </el-tabs>



  </div>
</template>

<script>

/** 近 7 天（含当天）：6 天前 00:00:00 ～ 当天 23:59:59.999，本地时间 */
function getAsnDefaultDateRangeMs() {
  const end = new Date();
  end.setHours(23, 59, 59, 999);
  const start = new Date();
  start.setDate(start.getDate() - 6);
  start.setHours(0, 0, 0, 0);
  return { startTime: start.getTime(), endTime: end.getTime() };
}

function pickAsnRowTime(row) {
  return row.createdAt ?? row.CreatedAt;
}

function formatAsnListTime(v) {
  if (v == null || v === '') {
    return '';
  }
  const d = v instanceof Date ? v : new Date(v);
  if (!Number.isNaN(d.getTime())) {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    const h = String(d.getHours()).padStart(2, '0');
    const min = String(d.getMinutes()).padStart(2, '0');
    const s = String(d.getSeconds()).padStart(2, '0');
    return `${y}-${m}-${day} ${h}:${min}:${s}`;
  }
  if (typeof v === 'string') {
    return v.length > 19 ? v.substring(0, 19).replace('T', ' ') : v;
  }
  return String(v);
}

export default {
  components: {


  },
  data() {
    return {

      //下前站点信息
      stepCNameXQ: "",
      stepInfoXQ: "",
      currentPalletXQZ: "",
      currentPalletXQY: "",

      //下后站点信息
      stepCNameXH: "",
      stepInfoXH: "",
      currentPalletXHZ: "",
      currentPalletXHY: "",

      //上站点信息
      stepCNameS: "",
      stepInfoS: "",
      currentPalletSZ: "",
      currentPalletSY: "",

      //滑道1站点信息
      stepCNameHd1: "",
      stepInfoHd1: "",
      currentPalletHd1Z: "",
      currentPalletHd1Y: "",

      //滑道2站点信息
      stepCNameHd2: "",
      stepInfoHd2: "",
      currentPalletHd2Z: "",
      currentPalletHd2Y: "",

      



      activeTab: 'Four',  // 设置默认活动标签，最顶部的分页标签  ,

      executingTaskList: [],
      currentPage: 1,
      pageSize: 10,
      total: 0,
      tableData: [], //  添加 tableData 初始化  

      asntableData:[],
      asnSyncCcode: '',
      asnSyncSubmitting: false,
      asnTableLoading: false,
      asnQuery: {
        ccode: '',
        cOrderCode: '',
        cInvCode: '',
        cInvName: '',
        cBatch: '',
        status: '',
        ...getAsnDefaultDateRangeMs(),
      },
      asnCurrentPage: 1,
      asnPageSize: 10,
      asnTotal: 0,

      outBoxForm: {
        supplierCode: '',
        boxCount: 1,
      },
      outBoxSubmitting: false,
      pendingBoxRecords: [],
      pendingBoxLoading: false,
      forceScanLoading: false,

    }
  },
  computed: {
    // 监控站点数据组合
    monitorStations() {
      return [
        {
          name: '【滑道1】',
          stepName: this.stepCNameHd1,
          stepInfo: this.stepInfoHd1,
          leftCode: this.currentPalletHd1Z,
          rightCode: this.currentPalletHd1Y
        },
        {
          name: '【滑道2】',
          stepName: this.stepCNameHd2,
          stepInfo: this.stepInfoHd2,
          leftCode: this.currentPalletHd2Z,
          rightCode: this.currentPalletHd2Y
        },
        {
          name: '【入库绑定】',
          code: 'StationWorkBinJob',
          stepName: this.stepCNameXQ,
          stepInfo: this.stepInfoXQ,
          leftCode: this.currentPalletXQZ,
          rightCode: this.currentPalletXQY
        },
        {
          name: '【叉车入库】',
          code: 'StationInStockJob',
          stepName: this.stepCNameXH,
          stepInfo: this.stepInfoXH,
          leftCode: this.currentPalletXHZ,
          rightCode: this.currentPalletXHY
        },
        {
          name: '【空箱出库】',
          stepName: this.stepCNameS,
          stepInfo: this.stepInfoS,
          leftCode: this.currentPalletSZ,
          rightCode: this.currentPalletSY
        }
      ];
    }
  },
  mounted() {
    // 初始化时根据当前激活的标签页调用对应接口
    this.loadDataForCurrentTab();
    
    // 每隔一段时间刷新数据，根据当前激活的标签页调用对应接口
    this.refreshInterval = setInterval(() => {
      this.loadDataForCurrentTab();
    }, 2000);
  },
  beforeUnmount() {
    // 组件销毁前清理定时器
    if (this.refreshInterval) {
      clearInterval(this.refreshInterval);
    }
  },

  methods: {
    // 根据当前激活的标签页加载对应的数据
    loadDataForCurrentTab() {
      if (this.activeTab === 'one') {
        // 入库单据：不使用定时刷新，由「查询 / 刷新 / 提交单据成功后」拉取
      } else if (this.activeTab === 'supplierOutBox') {
        this.fetchPendingBoxRecords();
      } else if (this.activeTab === 'third') {
        // 取箱历史记录标签页
        this.fetchTaskListexcute();
      } else if (this.activeTab === 'Four') {
        // 监控设备标签页
        this.fetchMonitorData();
      }
    },
    handleSizeChange(pageSize) {
      this.pageSize = pageSize;
      this.currentPage = 1; // 切换pageSize后，回到第一页  
      this.updateTableData();
    },
    handleCurrentChange(currentPage) {
      this.currentPage = currentPage;
      this.updateTableData();
    },
    // 更新表格数据（分页处理）
    updateTableData() {
      // 在这里进行数据处理，根据 currentPage 和 pageSize 从 executingTaskList 中截取需要显示的数据  
      const start = (this.currentPage - 1) * this.pageSize;
      const end = start + this.pageSize;
      this.tableData = this.executingTaskList.slice(start, end);
    },
    // 获取监控设备数据
    fetchMonitorData() {
      //滑道1站点
      fetch('http://192.168.20.93:327/Ecs/Station/stationInfo?stationCode=StationHdOneDXStockJob')
        .then(response => response.json())
        .then(data => {

          if (data.Step === "TrayToDock") {
            this.currentPalletHd1Z = "空";
            this.currentPalletHd1Y = "空";
          } else {
            this.currentPalletHd1Z = data.ZTempCode;
            this.currentPalletHd1Y = data.YTempCode;
          }
          this.stepCNameHd1 = data.StepName;
          this.stepInfoHd1 = data.StepInfo;

        })
        .catch(error => {
          console.error('Error fetching data: ', error);
        });

      //滑道2站点
      fetch('http://192.168.20.93:327/Ecs/Station/stationInfo?stationCode=StationHdTwoDXStockJob')
        .then(response => response.json())
        .then(data => {

          if (data.Step === "TrayToDock") {
            this.currentPalletHd2Z = "空";
            this.currentPalletHd2Y = "空";
          } else {
            this.currentPalletHd2Z = data.ZTempCode;
            this.currentPalletHd2Y = data.YTempCode;
          }
          this.stepCNameHd2 = data.StepName;
          this.stepInfoHd2 = data.StepInfo;

        })
        .catch(error => {
          console.error('Error fetching data: ', error);
        });

      //下前站点
      fetch('http://192.168.20.93:327/Ecs/Station/stationInfo?stationCode=StationWorkBinJob')
        .then(response => response.json())
        .then(data => {

          if (data.Step === "TrayToDock") {
            this.currentPalletG = "空";
          } else {
            this.currentPalletXQZ = data.ZTempCode;
            this.currentPalletXQY = data.YTempCode;
          }
          this.stepCNameXQ = data.StepName;
          this.stepInfoXQ = data.StepInfo;

        })
        .catch(error => {
          console.error('Error fetching data: ', error);
        });


      //下后站点
      fetch('http://192.168.20.93:327/Ecs/Station/stationInfo?stationCode=StationInStockJob')
        .then(response => response.json())
        .then(data => {

          if (data.Step === "TrayToDock") {
            this.currentPalletG = "空";
          } else {
            this.currentPalletXHZ = data.ZTempCode;
            this.currentPalletXHY = data.YTempCode;
          }
          this.stepCNameXH = data.StepName;
          this.stepInfoXH = data.StepInfo;

        })
        .catch(error => {
          console.error('Error fetching data: ', error);
        });

      //上站点
      fetch('http://192.168.20.93:327/Ecs/Station/stationInfo?stationCode=StationOutStockJob')
        .then(response => response.json())
        .then(data => {

          if (data.Step === "TrayToDock") {
            this.currentPalletG = "空";
          } else {
            this.currentPalletSZ = data.ZTempCode;
            this.currentPalletSY = data.YTempCode;
          }
          this.stepCNameS = data.StepName;
          this.stepInfoS = data.StepInfo;

        })
        .catch(error => {
          console.error('Error fetching data: ', error);
        });

    },

    normalizeOutBoxCount() {
      const raw = String(this.outBoxForm.boxCount ?? '').trim();
      const n = parseInt(raw, 10);
      if (!Number.isFinite(n) || n < 1) {
        this.outBoxForm.boxCount = 1;
      } else {
        this.outBoxForm.boxCount = n;
      }
    },
    incrementOutBoxCount() {
      this.normalizeOutBoxCount();
      const n = Number(this.outBoxForm.boxCount);
      this.outBoxForm.boxCount = (Number.isFinite(n) ? n : 1) + 1;
    },
    decrementOutBoxCount() {
      this.normalizeOutBoxCount();
      const n = Number(this.outBoxForm.boxCount);
      const cur = Number.isFinite(n) ? n : 1;
      this.outBoxForm.boxCount = cur > 1 ? cur - 1 : 1;
    },

    async submitAddOutBoxTasks() {
      this.normalizeOutBoxCount();
      const code = (this.outBoxForm.supplierCode || '').trim();
      const count = Number(this.outBoxForm.boxCount);
      if (!code) {
        this.$message({
          message: '请填写供应商代码',
          type: 'warning',
        });
        return;
      }
      if (!Number.isFinite(count) || count < 1) {
        this.$message({
          message: '箱数必须大于 0',
          type: 'warning',
        });
        return;
      }
      this.outBoxSubmitting = true;
      try {
        const response = await fetch('http://192.168.20.93:327/ecs/daerssx/addOutBoxTasks', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            accept: 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          },
          body: JSON.stringify({
            SupplierCode: code,
            BoxCount: count,
          }),
        });
        const text = await response.text();
        let errBody = null;
        try {
          errBody = text ? JSON.parse(text) : null;
        } catch {
          errBody = null;
        }
        if (!response.ok) {
          const msg =
            (errBody && (errBody.message || errBody.Message || errBody.title)) ||
            text ||
            `请求失败 (${response.status})`;
          throw new Error(msg);
        }
        this.$message({
          message: '出箱任务已创建',
          type: 'success',
        });
        this.fetchPendingBoxRecords();
      } catch (error) {
        console.error('addOutBoxTasks:', error);
        this.$message({
          message: '创建失败：' + (error.message || error),
          type: 'error',
        });
      } finally {
        this.outBoxSubmitting = false;
      }
    },

    async fetchPendingBoxRecords() {
      this.pendingBoxLoading = true;
      try {
        const response = await fetch('http://192.168.20.93:327/ecs/daerssx/getPendingBoxRecordsAsync', {
          method: 'GET',
          headers: {
            accept: 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          },
        });
        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`);
        }
        const data = await response.json();
        let list = [];
        if (Array.isArray(data)) {
          list = data;
        } else if (data && Array.isArray(data.boxRecords)) {
          list = data.boxRecords;
        } else if (data && Array.isArray(data.BoxRecords)) {
          list = data.BoxRecords;
        }
        this.pendingBoxRecords = list.map((item) => {
          const ts = item.timestamp ?? item.Timestamp;
          const formattedDate = ts ? String(ts).substring(0, 19).replace('T', ' ') : '';
          return {
            supplierCode: item.supplierCode ?? item.SupplierCode ?? '',
            boxNumber: item.boxNumber ?? item.BoxNumber ?? '',
            req_robot: formattedDate,
          };
        });
      } catch (error) {
        console.error('获取待处理料箱记录出错：', error);
        this.pendingBoxRecords = [];
      } finally {
        this.pendingBoxLoading = false;
      }
    },

    searchPuAsnList() {
      this.asnCurrentPage = 1;
      this.fetchPuAsnListPage();
    },
    resetAsnQuery() {
      this.asnQuery = {
        ccode: '',
        cOrderCode: '',
        cInvCode: '',
        cInvName: '',
        cBatch: '',
        status: '',
        ...getAsnDefaultDateRangeMs(),
      };
      this.asnCurrentPage = 1;
      this.fetchPuAsnListPage();
    },
    handleAsnSizeChange(size) {
      this.asnPageSize = size;
      this.asnCurrentPage = 1;
      this.fetchPuAsnListPage();
    },
    handleAsnCurrentChange(page) {
      this.asnCurrentPage = page;
      this.fetchPuAsnListPage();
    },
    async fetchPuAsnListPage() {
      this.asnTableLoading = true;
      try {
        const body = {
          pageIndex: this.asnCurrentPage - 1,
          pageSize: this.asnPageSize,
          ccode: (this.asnQuery.ccode || '').trim(),
          cOrderCode: (this.asnQuery.cOrderCode || '').trim(),
          cInvCode: (this.asnQuery.cInvCode || '').trim(),
          cInvName: (this.asnQuery.cInvName || '').trim(),
          cBatch: (this.asnQuery.cBatch || '').trim(),
          status: (this.asnQuery.status || '').trim(),
        };
        const startMs = this.asnQuery.startTime;
        const endMs = this.asnQuery.endTime;
        if (startMs != null && startMs !== '') {
          const t = Number(startMs);
          if (!Number.isNaN(t)) {
            body.startTime = new Date(t).toISOString();
          }
        }
        if (endMs != null && endMs !== '') {
          const t = Number(endMs);
          if (!Number.isNaN(t)) {
            body.endTime = new Date(t).toISOString();
          }
        }
        const response = await fetch('http://192.168.20.93:327/ecs/daerssx/puAsnListDetails/page', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            accept: 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          },
          body: JSON.stringify(body),
        });
        const text = await response.text();
        let data = null;
        try {
          data = text ? JSON.parse(text) : null;
        } catch {
          data = null;
        }
        if (!response.ok) {
          const msg =
            (data && (data.message || data.Message || data.title)) ||
            text ||
            `请求失败 (${response.status})`;
          throw new Error(msg);
        }
        if (data && data.status != null && String(data.status).toLowerCase() === 'error') {
          throw new Error(data.message || data.Message || '接口返回失败');
        }
        const items = data && Array.isArray(data.items) ? data.items : [];
        this.asntableData = items.map((row) => ({
          id: row.id,
          ccode: row.ccode,
          cOrderCode: row.cOrderCode,
          cInvName: row.cInvName,
          cInvCode: row.cInvCode,
          cBatch: row.cBatch,
          ipoQuantity: row.ipoQuantity,
          overQuantity: row.overQuantity,
          rowTime: formatAsnListTime(pickAsnRowTime(row)),
          status: row.status,
        }));
        if (data && typeof data.totalCount === 'number') {
          this.asnTotal = data.totalCount;
        } else {
          this.asnTotal = items.length;
        }
      } catch (error) {
        console.error('puAsnListDetails/page:', error);
        this.asntableData = [];
        this.asnTotal = 0;
        this.$message({
          message: '加载入库明细失败：' + (error.message || error),
          type: 'error',
        });
      } finally {
        this.asnTableLoading = false;
      }
    },
    async submitCode() {
      const ccode = (this.asnSyncCcode || '').trim();
      if (!ccode) {
        this.$message({ message: '请填写入库单号', type: 'warning' });
        return;
      }
      this.asnSyncSubmitting = true;
      try {
        const response = await fetch('http://192.168.20.93:327/ecs/daerssx/syncPuAsnListDetails', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            accept: 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          },
          body: JSON.stringify({ ccode }),
        });
        const text = await response.text();
        let data = null;
        try {
          data = text ? JSON.parse(text) : null;
        } catch {
          data = null;
        }
        if (!response.ok) {
          const msg =
            (data && (data.message || data.Message || data.title)) ||
            text ||
            `请求失败 (${response.status})`;
          throw new Error(msg);
        }
        if (data && data.status != null && String(data.status).toLowerCase() === 'error') {
          throw new Error(data.message || data.Message || '同步失败');
        }
        this.$message({ message: '同步成功', type: 'success' });
        await this.fetchPuAsnListPage();
      } catch (error) {
        console.error('syncPuAsnListDetails:', error);
        this.$message({
          message: '提交失败：' + (error.message || error),
          type: 'error',
        });
      } finally {
        this.asnSyncSubmitting = false;
      }
    },

    forceScan(stationCode) {
      this.$confirm('强制重新扫码并重新下发任务，确认执行？', '确认操作', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        if (!stationCode) {
          this.$message({ message: '该站点不支持强制扫码', type: 'warning' });
          return;
        }
        this.forceScanLoading = true;
        fetch('http://192.168.20.93:327/Ecs/Station/forceScan?stationCode=' + stationCode, {
          method: 'POST'
        })
        .then(response => response.json())
        .then(data => {
          this.forceScanLoading = false;
          if (data.success) {
            this.$message({ message: '强制扫码已触发', type: 'success' });
          } else {
            this.$message({ message: '触发失败：' + data.message, type: 'error' });
          }
        })
        .catch(error => {
          this.forceScanLoading = false;
          console.error('forceScan error:', error);
          this.$message({ message: '请求失败', type: 'error' });
        });
      }).catch(() => {});
    },

    async fetchTaskListexcute() {
      try {
        const response = await fetch('http://192.168.20.93:327/ecs/daerssx/getAllBoxRecordsByTaskIdAsync', {
          method: 'GET',
          headers: {
            'accept': 'text/plain',
            'X-Requested-With': 'XMLHttpRequest'
          }
        });

        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`);
        }

        const data = await response.json();

        if (!data) {
          this.executingTaskList = []; // 使用 executingTaskList  
          this.total = 0;  //同时初始化 total 为 0  
          this.updateTableData()
          return;
        }

        if (!Array.isArray(data)) {
          console.warn('返回的数据不是数组，设置taskList为空');
          this.executingTaskList = []; // 使用 executingTaskList  
          this.total = 0;  //同时初始化 total 为 0  
          this.updateTableData()
          return;
        }

        this.executingTaskList = data.map(item => {
          // 格式化 timestamp  
          const timestamp = item.timestamp;
          const formattedDate = timestamp ? timestamp.substring(0, 19).replace('T', ' ') : ''; // 提取 年-月-日 时:分:秒  

          return {
            supplierCode: item.supplierCode,
            boxNumber: item.boxNumber,
            req_robot: formattedDate, // 将格式化后的日期赋值给 req_robot  
          };
        });
        this.total = this.executingTaskList.length; //计算总数  
        this.updateTableData() //初始化表格数据  
      } catch (error) {
        console.error('获取任务列表出错：', error);
        this.executingTaskList = []; // 使用 executingTaskList  
        this.total = 0;  //同时初始化 total 为 0  
        this.updateTableData()
      }
    },

  },
  watch: {
    // 监听标签页切换，切换时调用对应接口
    activeTab() {
      this.loadDataForCurrentTab();
    }
  }



};
</script>

<style>
#info {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  color: #2c3e50;
  margin-top: 60px;
  font-size: 18px;
  margin-left: 10px;
  flex-wrap: wrap;
  /* 添加这行，让子元素可换行 */
}

/* 监控设备页面样式 */
.monitor-container {
  padding: 20px;
  background: #f5f7fa;
  min-height: 100%;
}

.monitor-title {
  text-align: center;
  font-size: 28px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 30px;
  padding-bottom: 15px;
  border-bottom: 3px solid #409eff;
}

.monitor-grid {
  margin-top: 20px;
}

.station-col {
  margin-bottom: 20px;
}

.station-card {
  height: 100%;
  border-radius: 8px;
  transition: all 0.3s ease;
  border: 1px solid #e4e7ed;
}

.station-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.12);
}

.station-header {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 10px 0;
}

.station-name {
  font-size: 18px;
  font-weight: 600;
  color: #409eff;
  letter-spacing: 1px;
}

.station-content {
  padding: 15px 0;
}

.info-row {
  display: flex;
  align-items: center;
  margin-bottom: 15px;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.info-row:last-of-type {
  margin-bottom: 20px;
  border-bottom: 2px solid #e4e7ed;
  padding-bottom: 15px;
}

.info-label {
  font-size: 14px;
  color: #909399;
  font-weight: 500;
  min-width: 80px;
  margin-right: 10px;
}

.info-value {
  font-size: 14px;
  color: #303133;
  font-weight: 600;
  flex: 1;
  word-break: break-all;
}

.code-row {
  display: flex;
  justify-content: space-between;
  gap: 15px;
  margin-top: 15px;
  padding-top: 15px;
  border-top: 2px solid #e4e7ed;
}

.code-item {
  flex: 1;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 15px;
  border-radius: 6px;
  text-align: center;
  box-shadow: 0 2px 8px rgba(102, 126, 234, 0.2);
  transition: all 0.3s ease;
}

.code-item:hover {
  transform: scale(1.05);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
}

.code-label {
  display: block;
  font-size: 12px;
  color: rgba(255, 255, 255, 0.9);
  margin-bottom: 8px;
  font-weight: 500;
}

.code-value {
  display: block;
  font-size: 16px;
  color: #ffffff;
  font-weight: 700;
  word-break: break-all;
}

/* 响应式设计 */
.supplier-outbox-page {
  padding: 16px 12px;
}

.outbox-section {
  margin-bottom: 20px;
  border-radius: 8px;
}

.outbox-section-title {
  font-weight: 600;
  font-size: 16px;
  color: #303133;
}

.outbox-section-hint {
  margin-left: 8px;
  font-size: 13px;
  color: #909399;
  font-weight: normal;
}

.outbox-form {
  align-items: center;
}

.outbox-submit-row {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 12px;
}

.outbox-step-btn {
  min-width: 48px;
  height: 40px;
  padding: 0 14px;
  font-size: 22px;
  font-weight: 600;
  line-height: 1;
}

.outbox-count-input {
  width: 64px;
  max-width: 64px;
  flex-shrink: 0;
}

.outbox-count-input :deep(.el-input__wrapper) {
  width: 100%;
  min-height: 40px;
  padding: 0 6px;
  background-color: #f5f7fa;
  box-sizing: border-box;
}

.outbox-count-input :deep(.el-input__inner) {
  text-align: center;
  font-size: 17px;
  font-weight: 600;
}

.outbox-table-header {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px 12px;
}

.outbox-table-header .el-button {
  margin-left: auto;
}

.asn-toolbar {
  padding: 12px 8px 8px;
}

.asn-section-divider {
  margin: 8px 0 16px;
}

.asn-sync-form,
.asn-query-form {
  flex-wrap: wrap;
  align-items: flex-start;
}

.asn-pagination {
  margin-top: 16px;
  justify-content: flex-end;
}

.monitor-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 20px;
  padding-top: 15px;
  border-top: 1px solid #e4e7ed;
}

.force-scan-btn {
  margin-top: 12px;
}

@media (max-width: 768px) {
  .monitor-container {
    padding: 10px;
  }
  
  .monitor-title {
    font-size: 22px;
    margin-bottom: 20px;
  }
  
  .code-row {
    flex-direction: column;
    gap: 10px;
  }
}
</style>
