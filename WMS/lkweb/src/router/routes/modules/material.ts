import type { AppRouteModule } from '/@/router/types';
import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const material: AppRouteModule = {
  path: '/material',
  name: 'Material',
  component: LAYOUT,
  //redirect: '/admin/abpUser',
  meta: {
    orderNo: 20,
    icon: 'ant-design:profile-outlined',
    title: t('routes.material.materialManagement'),
  },
  children: [
    {
      path: 'material',
      name: 'Material',
      component: () => import('/@/views/material/goodss/Goods.vue'),
      meta: {
        title: t('routes.material.goodsManagement'),
        policy: 'WarehouseManagement.GoodsManagement',
        icon: 'ant-design:profile-outlined',
      },
    },
    {
      path: 'jzm',
      name: 'Jzm',
      component: () => import('/@/views/material/goodss/Jzm.vue'),
      meta: {
        title: t('热处理/基准面上料'),
        policy: 'WarehouseManagement.GoodsManagement',
        icon: 'ant-design:profile-outlined',
      },
    },
    // {
    //   path: 'heatTreatment',
    //   name: 'HeatTreatment',
    //   component: () => import('/@/views/material/goodss/Rcl.vue'),
    //   meta: {
    //     title: t('热处理上料'),
    //     policy: 'WarehouseManagement.GoodsManagement',
    //     icon: 'ant-design:profile-outlined',
    //   },
    // },
    // {
    //   path: 'referencePlane',
    //   name: 'ReferencePlane',
    //   component: () => import('/@/views/material/goodss/ReferencePlane.vue'),
    //   meta: {
    //     title: t('基准面上料'),
    //     policy: 'WarehouseManagement.GoodsManagement',
    //     icon: 'ant-design:profile-outlined',
    //   },
    // },
  ],
};

export default material;
