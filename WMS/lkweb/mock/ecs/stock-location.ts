import { MockMethod } from 'vite-plugin-mock';

let taskIdCounter = 100;

interface ActiveTask {
  taskCode: string;
  locationCode: string;
  destination: string;
  status: string;
}

const activeTasks: Record<string, ActiveTask> = {};

const LANE3_CODES = ['1F0131', '1F0132', '1F0133', '1F0134', '1F0135', '1F0136', '1F0137'];
const LANE4_CODES = ['1F0138', '1F0139', '1F0140', '1F0141', '1F0142', '1F0143', '1F0144'];

function laneOuterCodes(code: string): string[] {
  const lane = LANE3_CODES.includes(code) ? LANE3_CODES : LANE4_CODES.includes(code) ? LANE4_CODES : [];
  const idx = lane.indexOf(code);
  return idx < 0 ? [] : lane.slice(0, idx);
}

const DEFAULT_DESTINATION = 'SSX0020650101';

const slidePositions = [
  { id: 29, locationCode: '', locationStatus: 'NoHave', runStatus: 'Enable', remark: '滑道1', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 30, locationCode: '', locationStatus: 'NoHave', runStatus: 'Enable', remark: '滑道2',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 31, locationCode: '1F0131', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道3-外', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 32, locationCode: '1F0132', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道3-2',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 33, locationCode: '1F0133', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道3-3',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 34, locationCode: '1F0134', locationStatus: 'NoHave', runStatus: 'Enable', remark: '滑道3-4', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 35, locationCode: '1F0135', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道3-5',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 36, locationCode: '1F0136', locationStatus: 'NoHave', runStatus: 'Enable', remark: '滑道3-6', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 37, locationCode: '1F0137', locationStatus: 'Have', runStatus: 'Disable', remark: '滑道3-内', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 41, locationCode: '1F0138', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道4-外', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 42, locationCode: '1F0139', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道4-2',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 43, locationCode: '1F0140', locationStatus: 'Full', runStatus: 'Enable', remark: '滑道4-3',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 44, locationCode: '1F0141', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道4-4',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 45, locationCode: '1F0142', locationStatus: 'NoHave', runStatus: 'Enable', remark: '滑道4-5', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 46, locationCode: '1F0143', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道4-6',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 47, locationCode: '1F0144', locationStatus: 'Have', runStatus: 'Enable', remark: '滑道4-内', createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 48, locationCode: '', locationStatus: 'NoHave', runStatus: 'Enable', remark: '输送线头下',   createdAt: '2024-06-01T08:00:00', updatedAt: null },
  { id: 49, locationCode: '', locationStatus: 'NoHave', runStatus: 'Enable', remark: '输送线头上', createdAt: '2024-06-01T08:00:00', updatedAt: null },

];

function buildTaskList() {
  return Object.values(activeTasks).map((t, i) => ({
    id: i + 1,
    taskCode: t.taskCode,
    pointA: t.locationCode,
    pointD: t.destination,
    taskStatus: t.status,
    createdAt: new Date().toISOString(),
    updatedAt: null,
    completedAt: null,
  }));
}

export default [
  {
    url: '/ecs/Ecs/StockLocation/list',
    method: 'get',
    response: () => [...slidePositions],
  },
  {
    url: '/ecs/Ecs/LocationTask/incomplete',
    method: 'get',
    response: () => buildTaskList(),
  },
  {
    url: '/ecs/Ecs/StockLocation/reset',
    method: 'post',
    response: ({ body }) => {
      const { locationCode } = body;
      const pos = slidePositions.find(p => p.locationCode === locationCode);
      if (pos) {
        pos.locationStatus = 'NoHave';
        pos.runStatus = 'Enable';
      }
      delete activeTasks[locationCode];
      return { success: true, message: '复位成功' };
    },
  },
  {
    url: '/ecs/Ecs/StockLocation/confirm',
    method: 'post',
    response: ({ body }) => {
      const { locationCode } = body;
      const pos = slidePositions.find(p => p.locationCode === locationCode);
      if (!pos) return { success: false, message: '点位不存在' };
      pos.locationStatus = 'Have';
      return { success: true, message: '已确认有货' };
    },
  },
  {
    url: '/ecs/Ecs/StockLocation/resetAll',
    method: 'post',
    response: () => {
      Object.keys(activeTasks).forEach(k => delete activeTasks[k]);
      slidePositions.forEach(p => {
        p.locationStatus = 'NoHave';
        p.runStatus = 'Enable';
      });
      return { success: true, message: '全部复位成功' };
    },
  },
  {
    url: '/ecs/Ecs/Rcs/CancelTask',
    method: 'post',
    response: ({ body }) => {
      const { taskCode } = body;
      const entry = Object.entries(activeTasks).find(([, v]) => v.taskCode === taskCode);
      if (entry) {
        delete activeTasks[entry[0]];
        const pos = slidePositions.find(p => p.locationCode === entry[1].locationCode);
        if (pos) {
          pos.locationStatus = 'Have';
          pos.runStatus = 'Enable';
        }
        return { success: true, message: '任务已取消' };
      }
      return { success: false, message: '任务不存在' };
    },
  },
  {
    url: '/ecs/Ecs/Rcs/CreateTask',
    method: 'post',
    response: ({ body }) => {
      const { locationCode, destination } = body;
      const pos = slidePositions.find(p => p.locationCode === locationCode);
      if (!pos) return { success: false, message: '点位不存在' };
      if (pos.runStatus !== 'Enable') return { success: false, message: '点位已禁用' };
      if (pos.locationStatus !== 'Have') return { success: false, message: '点位尚未确认有货，请先点击「确认有货」' };
      const blocked = laneOuterCodes(locationCode).filter(code => {
        const p = slidePositions.find(x => x.locationCode === code);
        return p && p.locationStatus === 'Have';
      });
      if (blocked.length) return { success: false, message: `外层库位 ${blocked.join('、')} 仍有货，无法创建巷道内任务` };
      if (activeTasks[locationCode]) return { success: false, message: '该点位已有任务在执行' };

      taskIdCounter += 1;
      const taskCode = `AGV${String(taskIdCounter).padStart(6, '0')}`;
      activeTasks[locationCode] = {
        taskCode,
        locationCode,
        destination: destination || DEFAULT_DESTINATION,
        status: '待下发',
      };
      pos.runStatus = 'Select';
      return { success: true, message: `任务已创建（${taskCode}），等待后台下发 RCS` };
    },
  },
  {
    url: '/ecs/Ecs/Rcs/CreateBatchTasks',
    method: 'post',
    response: ({ body }) => {
      const { lane } = body;
      const laneCodes = lane === '3' ? LANE3_CODES : lane === '4' ? LANE4_CODES : [];
      if (!laneCodes.length) return { success: false, message: `未知滑道: ${lane}` };

      const created: string[] = [];
      const skipped: string[] = [];
      for (const code of laneCodes) {
        const pos = slidePositions.find(p => p.locationCode === code);
        if (!pos) {
          skipped.push(`${code}(不存在)`);
          continue;
        }
        if (pos.runStatus !== 'Enable') {
          skipped.push(`${code}(未启用)`);
          continue;
        }
        if (pos.locationStatus !== 'Have') {
          pos.locationStatus = 'Have';
        }
        if (activeTasks[code]) {
          skipped.push(`${code}(已有在途任务)`);
          continue;
        }
        taskIdCounter += 1;
        const taskCode = `AGV${String(taskIdCounter).padStart(6, '0')}`;
        activeTasks[code] = {
          taskCode,
          locationCode: code,
          destination: DEFAULT_DESTINATION,
          status: '待下发',
        };
        pos.runStatus = 'Select';
        created.push(code);
      }
      const message =
        created.length > 0
          ? `已创建 ${created.length} 个任务（由外到内）：${created.join('、')}` +
            (skipped.length ? `；跳过：${skipped.join('、')}` : '')
          : `未创建任务` + (skipped.length ? `；跳过：${skipped.join('、')}` : '');
      return { success: created.length > 0, message };
    },
  },
] as MockMethod[];
