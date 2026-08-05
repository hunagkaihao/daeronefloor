import { defHttp } from '/@/utils/http/axios';

export interface StockLocationDto {
  id: number;
  locationCode: string;
  locationStatus: string;
  runStatus: string;
  remark: string;
  createdAt: string;
  updatedAt: string;
}

const ECS_API_ROOT_DEFAULT = 'http://192.168.20.93:327';
// 192.168.20.93:327

/** ECS 根地址，与 .env 中 VITE_GLOB_ECS_API_URL 一致 */
export function getEcsApiRoot(): string {
  const base = import.meta.env.VITE_GLOB_ECS_API_URL;
  return base ? String(base).replace(/\/$/, '') : ECS_API_ROOT_DEFAULT;
}

const ecsHttpOptions = {
  joinPrefix: false,
  apiUrl: '',
  isTransformResponse: false,
  withToken: false,
} as const;

function getStockLocationListUrl(): string {
  return `${getEcsApiRoot()}/Ecs/StockLocation/list`;
}

export interface EcsCommandResult {
  success?: boolean;
  Success?: boolean;
  message?: string;
  Message?: string;
  code?: number | string;
  Code?: number | string;
}

/** 兼容 ECS 返回 camelCase / PascalCase / code */
export function ecsCommandSucceeded(res: Recordable | null | undefined): boolean {
  if (res == null) return false;
  const v = res.success ?? res.Success;
  if (v === true || v === 'true' || v === 'True' || v === 1) return true;
  if (v === false || v === 'false' || v === 'False' || v === 0) return false;
  const code = res.code ?? res.Code;
  if (code === 0 || code === '0') return true;
  return false;
}

export function ecsCommandMessage(res: Recordable | null | undefined): string {
  if (res == null) return '';
  const m = res.message ?? res.Message;
  return m != null ? String(m) : '';
}

/** 确认有货：将库位 LocationStatus 置为 Have（POST） */
export async function confirmStockLocationHave(locationCode: string): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/StockLocation/confirm`,
      data: { locationCode },
    },
    ecsHttpOptions
  );
}

/** 按点位编码复位（POST） */
export async function resetStockLocationByCode(locationCode: string): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/StockLocation/reset`,
      data: { locationCode },
    },
    ecsHttpOptions
  );
}

/** 一键全部复位（POST） */
export async function resetAllStockLocations(): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/StockLocation/resetAll`,
      data: {},
    },
    ecsHttpOptions
  );
}

export async function fetchStockLocationList(_params?: Recordable): Promise<StockLocationDto[]> {
  return defHttp.get<StockLocationDto[]>({ url: getStockLocationListUrl() }, ecsHttpOptions);
}

/** 滑道未完成/在途任务（ECS） */
export interface LocationTaskDto {
  id: number;
  taskCode: string;
  pointA: string;
  pointD: string;
  taskStatus: string;
  createdAt: string;
  updatedAt: string | null;
  completedAt: string | null;
}

export async function fetchIncompleteLocationTasks(): Promise<LocationTaskDto[]> {
  return defHttp.get<LocationTaskDto[]>(
    { url: `${getEcsApiRoot()}/Ecs/LocationTask/incomplete` },
    ecsHttpOptions
  );
}

/** 滑道 RCS 创建搬运任务（POST，body: { locationCode, destination? }）。
 *  后端只写库为「待下发」，由后台任务按 FIFO 择机下发 RCS；destination 为空时后端默认用 SSXXCode。 */
export async function createSlideTask(locationCode: string, destination?: string): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/Rcs/CreateTask`,
      data: destination ? { locationCode, destination } : { locationCode },
    },
    ecsHttpOptions
  );
}

/** 一键下发：为整条巷道（lane=3/4）按外→内批量创建搬运任务（POST，body: { lane }） */
export async function createLaneBatchTasks(lane: string): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/Rcs/CreateBatchTasks`,
      data: { lane },
    },
    ecsHttpOptions
  );
}

/** 滑道 RCS 任务取消（POST，body: { taskCode }） */
export async function cancelEcsRcsTask(taskCode: string): Promise<EcsCommandResult> {
  return defHttp.post<EcsCommandResult>(
    {
      url: `${getEcsApiRoot()}/Ecs/Rcs/CancelTask`,
      data: { taskCode },
    },
    ecsHttpOptions
  );
}

/** 货位状态展示 */
export function formatStockLocationStatus(text: string) {
  const map: Record<string, string> = {
    NoHave: '无货',
    Have: '有货',
    Full: '满货',
  };
  return map[text] ?? text;
}

/** 运行状态展示 */
export function formatStockRunStatus(text: string) {
  const map: Record<string, string> = {
    enable: '空闲',
    select: '搬运',
    disable: '禁用',
    Enable: '空闲',
    Select: '搬运',
    Disable: '禁用',
  };
  return map[text] ?? text;
}
