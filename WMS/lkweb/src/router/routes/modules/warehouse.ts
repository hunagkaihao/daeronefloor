import type { AppRouteModule } from '/@/router/types';
import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const warehouse: AppRouteModule = {
  path: '/warehouse',
  name: 'Warehouse',
  component: LAYOUT,
  //redirect: '/admin/abpUser',
  meta: {
    orderNo: 30,
    icon: 'ant-design:table-outlined',
    title: t('routes.warehouse.warehouseManagement'),
  },
  children: [
    // {
    //   path: 'ware',
    //   name: 'Ware',
    //   component: () => import('/@/views/warehouse/cells/Ware.vue'),
    //   meta: {
    //     title: t('仓库管理'),
    //     policy: 'WarehouseManagement.CellManagement',
    //     icon: 'ant-design:home-outlined',
    //   },
    // },
    {
      path: 'cell',
      name: 'Cell',
      component: () => import('/@/views/warehouse/cells/Cell.vue'),
      meta: {
        title: t('routes.warehouse.cellManagement'),
        policy: 'WarehouseManagement.CellManagement',
        icon: 'ant-design:border-outlined',
      },
    },
    // {
    //   path: 'station',
    //   name: 'Station',
    //   component: () => import('/@/views/warehouse/stations/Station.vue'),
    //   meta: {
    //     title: t('routes.warehouse.stationManagement'),
    //     policy: 'WarehouseManagement.CellManagement',
    //     icon: 'ant-design:gateway-outlined',
    //   },
    // },
    // {
    //   path: 'cellchart',
    //   name: 'cellchart',
    //   component: () => import('/@/views/warehouse/cells/CellChart.vue'),
    //   meta: {
    //     title: t('库位状态图'),
    //     icon: 'ant-design:table-outlined',
    //   },
    // },
    {
      path: 'storageBox',
      name: 'StorageBox',
      component: () => import('/@/views/warehouse/storageBoxs/StorageBox.vue'),
      meta: {
        title: t('容器管理'),
        policy: 'WarehouseManagement.StorageBoxManagement',
        icon: 'ant-design:insert-row-below-outlined',
      },
    },
    {
      path: 'stockLocation',
      name: 'StockLocation',
      component: () => import('/@/views/warehouse/stockLocations/StockLocation.vue'),
      meta: {
        title: t('滑道点位管理'),
        policy: 'WarehouseManagement.CellManagement',
        icon: 'ant-design:cluster-outlined',
      },
    },
    // {
    //   path: 'containerTypes',
    //   name: 'ContainerTypes',
    //   component: () => import('/@/views/warehouse/storageBoxs/ContainerTypes.vue'),
    //   meta: {
    //     title: t('容器类型管理'),
    //     policy: 'WarehouseManagement.StorageBoxManagement',
    //     icon: 'ant-design:contacts-outlined',
    //   },
    // },
    // {
    //   path: 'shelf',
    //   name: 'Shelf',
    //   component: () => import('/@/views/warehouse/shelfs/Shelf.vue'),
    //   meta: {
    //     title: t('routes.warehouse.shelfManagement'),
    //     // policy: 'WarehouseManagement.ShelfManagement',
    //     icon: 'ant-design:skin-outlined',
    //   },
    // },
    // {
    //   path: 'testSite',
    //   name: 'TestSite',
    //   component: () => import('/@/views/warehouse/testSites/TestSite.vue'),
    //   meta: {
    //     title: t('检校点维护'),
    //     // policy: 'WarehouseManagement.TestSiteManagement',
    //     icon: 'ant-design:skin-outlined',
    //   },
    // },
  ],
};

export default warehouse;
