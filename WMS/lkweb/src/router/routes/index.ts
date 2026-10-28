import type { AppRouteRecordRaw, AppRouteModule } from '/@/router/types';

import { PAGE_NOT_FOUND_ROUTE, REDIRECT_ROUTE } from '/@/router/routes/basic';

import { mainOutRoutes } from './mainOut';
import { PageEnum } from '/@/enums/pageEnum';
import { t } from '/@/hooks/web/useI18n';

const modules = import.meta.globEager('./modules/**/*.ts');

const routeModuleList: AppRouteModule[] = [];

Object.keys(modules).forEach((key) => {
  const mod = modules[key].default || {};
  const modList = Array.isArray(mod) ? [...mod] : [mod];
  routeModuleList.push(...modList);
});

export const asyncRoutes = [PAGE_NOT_FOUND_ROUTE, ...routeModuleList];

export const RootRoute: AppRouteRecordRaw = {
  path: '/',
  name: 'Root',
  redirect: PageEnum.BASE_HOME,
  meta: {
    title: 'Root',
  },
};

export const LoginRoute: AppRouteRecordRaw = {
  path: '/login',
  name: 'Login',
  component: () => import('/@/views/sys/login/Login.vue'),
  meta: {
    title: t('routes.basic.login'),
  },
};
//新增移动端登录
export const MobileLoginRoute: AppRouteRecordRaw = {
  path: '/mobilelogin',
  name: 'MobileLogin',
  component: () => import('/@/views/mobile/login/Login.vue'),
  meta: {
    title: t('routes.basic.login'),
    ignoreAuth: true,
  },
};
//新增移动端主页
export const MobileHomeRoute: AppRouteRecordRaw = {
  path: '/mobilehome',
  name: 'MobileHome',
  component: () => import('/@/views/mobile/home/home.vue'),
  meta: {
    title: t('主页'),
  },
};
//新增检前上架
export const PutShelfBeforeRoute: AppRouteRecordRaw = {
  path: '/putshelfbefore',
  name: 'PutShelfBefore',
  component: () => import('/@/views/mobile/business/PutShelfBeforeTest.vue'),
  meta: {
    title: t('检前上架'),
    ignoreAuth: true,
  },
};

//新增检前上架
export const OffShelfBeforeRoute: AppRouteRecordRaw = {
  path: '/offshelfbefore',
  name: 'OffShelfBeforeTest',
  component: () => import('/@/views/mobile/business/OffShelfBeforeTest.vue'),
  meta: {
    title: t('检前下架'),
    ignoreAuth: true,
  },
};

//新增检后上架
export const PutShelfAfterRoute: AppRouteRecordRaw = {
  path: '/putshelfafter',
  name: 'putShelfAfterTest',
  component: () => import('/@/views/mobile/business/PutShelfAfterTest.vue'),
  meta: {
    title: t('检后上架'),
    ignoreAuth: true,
  },
};

export const OffShelfAfterRoute: AppRouteRecordRaw = {
  path: '/offshelfafter',
  name: 'OffShelfAfterTest',
  component: () => import('/@/views/mobile/business/OffShelfAfterTest.vue'),
  meta: {
    title: t('检后下架'),
    ignoreAuth: true,
  },
};

export const putShelfStockInincomingRoute: AppRouteRecordRaw = {
  path: '/putShelfStockInincoming',
  name: 'PutShelfStockInincoming',
  component: () => import('/@/views/mobile/business/Incellincoming.vue'),
  meta: {
    title: t('来料检验入库'),
    ignoreAuth: true,
  },
};



export const putShelfStockInRoute: AppRouteRecordRaw = {
  path: '/putShelfStockIn',
  name: 'PutShelfStockIn',
  component: () => import('/@/views/mobile/business/Incell.vue'),
  meta: {
    title: t('入库'),
    ignoreAuth: true,
  },
};

export const putShelfStockInJZMRoute: AppRouteRecordRaw = {
  path: '/putShelfStockInJZM',
  name: 'PutShelfStockInJZM',
  component: () => import('/@/views/mobile/business/IncellJZM.vue'),
  meta: {
    title: t('入库'),
    ignoreAuth: true,
  },
};




export const putShelfStockInPCRoute: AppRouteRecordRaw = {
  path: '/putShelfStockInPC',
  name: 'PutShelfStockInPC',
  component: () => import('/@/views/pcview/Incell.vue'),
  meta: {
    title: t('入库'),
    ignoreAuth: true,
  },
};

export const outCellPC: AppRouteRecordRaw = {
  path: '/outCellPC',
  name: 'outCellPC',
  component: () => import('/@/views/pcview/Outcell.vue'),
  meta: {
    title: t('出库'),
    ignoreAuth: true,
  },
};

export const outCellRCL: AppRouteRecordRaw = {
  path: '/outCellRCL',
  name: 'outCellRCL',
  component: () => import('/@/views/mobile/business/OutcellRCL.vue'),
  meta: {
    title: t('出库'),
    ignoreAuth: true,
  },
};


export const outCell: AppRouteRecordRaw = {
  path: '/outCell',
  name: 'outCell',
  component: () => import('/@/views/mobile/business/Outcell.vue'),
  meta: {
    title: t('出库'),
    ignoreAuth: true,
  },
};

/** 委外叫料（移动端新页，初版与基准面叫料 /outCell 一致，后续可单独改） */
export const outCellOutsourceCallRoute: AppRouteRecordRaw = {
  path: '/outCellOutsourceCall',
  name: 'OutCellOutsourceCall',
  component: () => import('/@/views/mobile/business/OutcellOutsourceCall.vue'),
  meta: {
    title: t('委外叫料'),
    ignoreAuth: true,
  },
};

export const EmptyoutCell: AppRouteRecordRaw = {
  path: '/EmptyoutCell',
  name: 'EmptyoutCell',
  component: () => import('/@/views/mobile/business/EmptyOutcell.vue'),
  meta: {
    title: t('空容器出库'),
    ignoreAuth: true,
  },
};

export const EmptyoutCellPC: AppRouteRecordRaw = {
  path: '/EmptyoutCellPC',
  name: 'EmptyoutCellPC',
  component: () => import('/@/views/pcview/EmptyOutcell.vue'),
  meta: {
    title: t('空容器出库'),
    ignoreAuth: true,
  },
};

export const EmptyinCell: AppRouteRecordRaw = {
  path: '/EmptyinCell',
  name: 'EmptyinCell',
  component: () => import('/@/views/mobile/business/EmptyIncell.vue'),
  meta: {
    title: t('空容器入库'),
    ignoreAuth: true,
  },
};
export const EmptyinCellPC: AppRouteRecordRaw = {
  path: '/EmptyinCellPC',
  name: 'EmptyinCellPC',
  component: () => import('/@/views/pcview/EmptyIncell.vue'),
  meta: {
    title: t('空容器入库'),
    ignoreAuth: true,
  },
};
export const EmptyinCellRCLFD: AppRouteRecordRaw = {
  path: '/EmptyinCellRCLFD',
  name: 'EmptyinCellRCLFD',
  component: () => import('/@/views/mobile/business/EmptyIncellRCLFD.vue'),
  meta: {
    title: t('空容器入库'),
    ignoreAuth: true,
  },
};


export const offShelfStockOutRoute: AppRouteRecordRaw = {
  path: '/offShelfStockOut',
  name: 'OffShelfStockOut',
  component: () => import('/@/views/mobile/business/OffShelfStockOut.vue'),
  meta: {
    title: t('出库下架'),
    ignoreAuth: true,
  },
};

export const outCellHotWait: AppRouteRecordRaw = {
  path: '/outCellHotWait',
  name: 'outCellHotWait',
  component: () => import('/@/views/mobile/business/OutcellHotWait.vue'),
  meta: {
    title: t('出库'),
    ignoreAuth: true,
  },
};

export const outCellHotWaitGround: AppRouteRecordRaw = {
  path: '/outCellHotWaitGround',
  name: 'outCellHotWaitGround',
  component: () => import('/@/views/mobile/business/OutcellHotWaitGround.vue'),
  meta: {
    title: t('地面-热翻斗备料'),
    ignoreAuth: true,
  },
};

export const outCellWaitToHot: AppRouteRecordRaw = {
  path: '/outcellWaitToHot',
  name: 'outcellWaitToHot',
  component: () => import('/@/views/mobile/business/OutcellWaitToHot.vue'),
  meta: {
    title: t('出库'),
    ignoreAuth: true,
  },
};

export const outCellWaitToHotGround: AppRouteRecordRaw = {
  path: '/outCellWaitToHotGround',
  name: 'outCellWaitToHotGround',
  component: () => import('/@/views/mobile/business/OutcellWaitToHotGround.vue'),
  meta: {
    title: t('地面-热翻斗叫料'),
    ignoreAuth: true,
  },
};

export const hotTurnoverMaterialTask: AppRouteRecordRaw = {
  path: '/hotTurnoverMaterialTask',
  name: 'hotTurnoverMaterialTask',
  component: () => import('/@/views/mobile/business/HotTurnoverMaterialTask.vue'),
  meta: {
    title: t('热翻斗备料任务下发'),
    ignoreAuth: true,
  },
};

export const hotTurnoverMaterialTaskGround: AppRouteRecordRaw = {
  path: '/hotTurnoverMaterialTaskGround',
  name: 'hotTurnoverMaterialTaskGround',
  component: () => import('/@/views/mobile/business/HotTurnoverMaterialTask.vue'),
  meta: {
    title: t('地面-热翻斗备料任务下发'),
    ignoreAuth: true,
  },
};

export const preCallTaskList: AppRouteRecordRaw = {
  path: '/preCallTaskList',
  name: 'preCallTaskList',
  component: () => import('/@/views/mobile/business/PreCallTaskList.vue'),
  meta: {
    title: t('热翻斗备料任务查看'),
    ignoreAuth: true,
  },
};

export const preCallTaskListGround: AppRouteRecordRaw = {
  path: '/preCallTaskListGround',
  name: 'preCallTaskListGround',
  component: () => import('/@/views/mobile/business/PreCallTaskList.vue'),
  meta: {
    title: t('地面-热翻斗备料任务查看'),
    ignoreAuth: true,
  },
};

/** 来料热处理：热翻空箱入大输送线上层（F006，终点 92-1-2） */
export const hotFlipperEmptyReturnConveyorRoute: AppRouteRecordRaw = {
  path: '/hotFlipperEmptyReturnConveyor',
  name: 'HotFlipperEmptyReturnConveyor',
  component: () => import('/@/views/mobile/business/HotFlipperEmptyReturnConveyor.vue'),
  meta: {
    title: t('热翻斗空箱回输送线'),
    ignoreAuth: true,
  },
};

/** 移动端：滑道3/4 AGV任务下发，复用已包含一键下发操作的滑道任务页面。 */
export const mobileSlideTask34Route: AppRouteRecordRaw = {
  path: '/mobileSlideTask34',
  name: 'MobileSlideTask34',
  component: () => import('/@/views/mobile/business/MobileSlideTask.vue'),
  meta: {
    title: t('滑道3/4任务下发'),
    ignoreAuth: true,
  },
};

/** 移动端：滑道任务（内容与 PC 滑道点位管理一致） */
export const mobileSlideTaskRoute: AppRouteRecordRaw = {
  path: '/mobileSlideTask',
  name: 'MobileSlideTask',
  component: () => import('/@/views/mobile/business/MobileSlideTask.vue'),
  meta: {
    title: t('滑道任务'),
    ignoreAuth: true,
  },
};

// Basic routing without permission
export const basicRoutes = [
  LoginRoute,
  MobileLoginRoute,
  MobileHomeRoute,
  PutShelfBeforeRoute,
  OffShelfBeforeRoute,
  PutShelfAfterRoute,
  OffShelfAfterRoute,
  putShelfStockInRoute,
  putShelfStockInincomingRoute,
  putShelfStockInJZMRoute,
  offShelfStockOutRoute,
  outCell,
  outCellOutsourceCallRoute,
  outCellRCL,
  outCellHotWait,
  outCellHotWaitGround,
  outCellWaitToHot,
  outCellWaitToHotGround,
  hotTurnoverMaterialTask,
  hotTurnoverMaterialTaskGround,
  preCallTaskList,
  preCallTaskListGround,
  hotFlipperEmptyReturnConveyorRoute,
  mobileSlideTaskRoute,
  mobileSlideTask34Route,
  outCellPC,
  EmptyinCell,
  EmptyinCellPC,
  EmptyinCellRCLFD,
  EmptyoutCell,
  EmptyoutCellPC,
  putShelfStockInPCRoute,
  RootRoute,
  ...mainOutRoutes,
  REDIRECT_ROUTE,
  PAGE_NOT_FOUND_ROUTE,
  
];
