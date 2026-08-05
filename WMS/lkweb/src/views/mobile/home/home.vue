<template>
  <div class="components-input-demo-presuffix mobile-home">
    <a-page-header class="mobile-home-header" title="主页">
      <template #extra>
        <a-space>
          <!-- <close-circle-outlined @click="handleLoginOut" style="font-size: 24px" /> -->
        </a-space>
      </template>
    </a-page-header>

    <div class="mobile-home-section-box mobile-home-section-box--below-header">
      <span class="mobile-home-section-tag">来料检验</span>
      <a-row justify="center" :gutter="[6, 10]" class="mobile-home-section-inner mobile-home-grid-row">
        <a-col :span="12">
          <a-row justify="center">
            <a-space>
              <CodeTwoTone @click="putShelfStockInincoming" class="mobile-home-icon" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">来料检验组盘入库</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <a-space>
              <ShopTwoTone @click="outCellOutsourceCall" class="mobile-home-icon" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">委外叫料</span>
          </a-row>
        </a-col>
      </a-row>
    </div>





    <div class="mobile-home-section-box">
      <span class="mobile-home-section-tag">热处理</span>
      <a-row justify="center" class="mobile-home-section-inner mobile-home-section-inner--triple">
        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <UpSquareTwoTone @click="handleDisabledCall" :twoToneColor="['#bfbfbf', '#d9d9d9']" style="font-size: 72px; cursor: not-allowed;" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span style="color: #bfbfbf;">热处理叫料</span>
          </a-row>
        </a-col>

        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <ContainerTwoTone @click="EmptyoutCell" style="font-size: 72px" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span>补充空容器</span>
          </a-row>
        </a-col>

        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <CodeTwoTone @click="putShelfStockIn" style="font-size: 72px" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span>热处理完工入库</span>
          </a-row>
        </a-col>
      </a-row>
    </div>

    <div class="mobile-home-section-box">
      <span class="mobile-home-section-tag">基准面</span>
      <a-row justify="center" class="mobile-home-section-inner mobile-home-section-inner--triple">
        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <UpSquareTwoTone @click="outCell" style="font-size: 72px" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span>基准面叫料</span>
          </a-row>
        </a-col>

        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <ContainerTwoTone @click="EmptyinCell" style="font-size: 72px" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span>空容器入库</span>
          </a-row>
        </a-col>

        <a-col :span="5">
          <a-row justify="center">
            <a-space>
              <CodeTwoTone @click="putShelfStockInJZM" style="font-size: 72px" />
            </a-space>
          </a-row>
          <a-row justify="center">
            <span>基准面完工入库</span>
          </a-row>
        </a-col>
      </a-row>
    </div>

    <!-- <a-row justify="center" style="margin-top: 20px; margin-bottom: 20px">
      <a-col :span="8">
        <a-row justify="center">
          <a-space>
            <DatabaseTwoTone @click="stock" style="font-size: 72px" />
          </a-space>
        </a-row>
        <a-row justify="center">
          <span>任务管理</span>
        </a-row>
      </a-col>
      <a-col :span="8"></a-col>
    </a-row> -->

    <div class="mobile-home-section-box">
      <span class="mobile-home-section-tag">来料热处理</span>
      <a-row justify="center" :gutter="[6, 10]" class="mobile-home-grid-row">
        <a-col :span="12">
          <a-row justify="center">
            <MinusSquareTwoTone @click="outCellHotWaitGround" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">地面-热翻斗备料</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <UpSquareTwoTone @click="outCellWaitToHotGround" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">地面-热翻斗叫料</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <CarryOutTwoTone @click="hotTurnoverMaterialTaskGround" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">地面-热翻斗备料任务下发</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <DatabaseTwoTone @click="preCallTaskListGround" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">地面-热翻斗备料任务查看</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <AppstoreTwoTone @click="hotFlipperEmptyReturnConveyor" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">热翻斗空箱回输送线</span>
          </a-row>
        </a-col>
        <a-col :span="12">
          <a-row justify="center">
            <PlusSquareTwoTone @click="mobileSlideTask" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">滑道任务</span>
          </a-row>
        </a-col>
      <!--   <a-col :span="12">
          <a-row justify="center">
            <MinusSquareTwoTone @click="mobileSlideTask34" class="mobile-home-icon" />
          </a-row>
          <a-row justify="center">
            <span class="mobile-home-label">滑道3/4任务下发</span>
          </a-row>
        </a-col> -->
      </a-row>
    </div>

  </div>
</template>
<script lang="ts">
import { defineComponent } from 'vue';
import {
  UpSquareTwoTone,
  CloseCircleOutlined,
  DatabaseTwoTone,
  ContainerTwoTone,
  CodeTwoTone,
  ShopTwoTone,
  CarryOutTwoTone,
  MinusSquareTwoTone,
  AppstoreTwoTone,
  PlusSquareTwoTone,
} from '@ant-design/icons-vue';
import { router } from '/@/router';
import { AppLocalePicker, AppDarkModeToggle } from '/@/components/Application';
import { useGlobSetting } from '/@/hooks/setting';
import { useI18n } from '/@/hooks/web/useI18n';
import { useDesign } from '/@/hooks/web/useDesign';
import { useLocaleStore } from '/@/store/modules/locale';
import { useUserStore } from '/@/store/modules/user';
import { message } from 'ant-design-vue';
export default defineComponent({
  name: 'MobileHome',
  components: {
    UpSquareTwoTone,
    CloseCircleOutlined,
    DatabaseTwoTone,
    ContainerTwoTone,
    CodeTwoTone,
    ShopTwoTone,
    CarryOutTwoTone,
    MinusSquareTwoTone,
    AppstoreTwoTone,
    PlusSquareTwoTone,
  },
  setup() {
    const { t } = useI18n();
    const userStore = useUserStore();
    const test = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putshelfbefore');
    };

    const putshelfbefore = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putshelfbefore');
    };

    const offshelfbefore = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/offshelfbefore');
    };

    const putshelfafter = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putshelfafter');
    };
    const offshelfafter = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/offshelfafter');
    };
    const putShelfStockInincoming = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putShelfStockInincoming');
    };

    const outCellOutsourceCall = async () => {
      await router.replace('/outCellOutsourceCall');
    };
    const putShelfStockIn = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putShelfStockIn');
    };
    const putShelfStockInJZM = async () => {
      // alert(1);
      // $router.go('/putshelfbefore');
      await router.replace('/putShelfStockInJZM');
    };
    const offShelfStockOut = async () => {
      await router.replace('/offShelfStockOut');
    };

    // 热处理叫料功能已关闭
    // const outCellRCL = async () => {
    //   await router.replace('/outCellRCL');
    // };

    const handleDisabledCall = () => {
      message.warning('该叫料已关闭');
    };


    const outCell = async () => {
      await router.replace('/outCell');
    };


    const stock = async () => {
      await router.replace('/stockM');
    };

    const EmptyoutCell = async () => {
      await router.replace('/EmptyOutcell');
    };



    const EmptyinCell = async () => {
      await router.replace('/EmptyIncell');
    };

    const outCellHotWaitGround = async () => {
      await router.replace('/outCellHotWaitGround');
    };

    const outCellWaitToHotGround = async () => {
      await router.replace('/outCellWaitToHotGround');
    };

    const hotTurnoverMaterialTaskGround = async () => {
      await router.replace('/hotTurnoverMaterialTaskGround');
    };

    const preCallTaskListGround = async () => {
      await router.replace('/preCallTaskListGround');
    };

    const hotFlipperEmptyReturnConveyor = async () => {
      await router.replace('/hotFlipperEmptyReturnConveyor');
    };

    const mobileSlideTask = async () => {
      await router.replace('/mobileSlideTask');
    };

    const mobileSlideTask34 = async () => {
      await router.replace('/mobileSlideTask34');
    };

    function handleLoginOut() {
      userStore.mobilelogout(true);
    }
    return {
      test,
      stock,
      putshelfbefore,
      offshelfbefore,
      putshelfafter,
      offshelfafter,
      putShelfStockInincoming,
      outCellOutsourceCall,
      putShelfStockIn,
      putShelfStockInJZM,
      offShelfStockOut,
      outCell,
      // outCellRCL,
      handleDisabledCall,
      EmptyinCell,
      EmptyoutCell,
      t,
      handleLoginOut,
      outCellHotWaitGround,
      outCellWaitToHotGround,
      hotTurnoverMaterialTaskGround,
      preCallTaskListGround,
      hotFlipperEmptyReturnConveyor,
      mobileSlideTask,
      mobileSlideTask34,
    };
  },
});
</script>

<style scoped>
.mobile-home-header {
  border: 1px solid rgb(235, 237, 240);
}

.mobile-home-section-box {
  position: relative;
  margin: 12px 4px 4px;
  padding: 7px 2px 2px;
  border: 1px solid #bfbfbf;
  border-radius: 8px;
  background: #fafafa;
}

.mobile-home-section-tag {
  position: absolute;
  top: -10px;
  left: 14px;
  padding: 0 8px;
  line-height: 1;
  font-size: 12px;
  color: #8c8c8c;
  background: #fff;
  border-radius: 4px;
}

.mobile-home-section-box--below-header {
  margin-top: 10px;
}

.mobile-home-section-inner {
  margin-top: 2px !important;
  margin-bottom: 6px !important;
}

.mobile-home-section-inner--triple {
  margin-right: 25px;
}

.mobile-home-grid-row {
  padding: 1px 0 0;
  margin-bottom: 4px !important;
}

.mobile-home-icon {
  font-size: 72px;
  cursor: pointer;
}

.mobile-home-label {
  display: block;
  margin-top: 3px;
  text-align: center;
  font-size: 12px;
  line-height: 1.35;
  padding: 0 2px;
  word-break: break-all;
}

</style>
