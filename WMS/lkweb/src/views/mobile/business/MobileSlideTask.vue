<template>
  <div class="mobile-slide-task">
    <a-page-header
      title="滑道任务"
      class="mobile-slide-task-header"
      @back="() => router.replace('/mobilehome')"
    />
    <div class="mobile-slide-task-body">
      <StockLocation compact-mobile />
    </div>
  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { router } from '/@/router';
  import StockLocation from '/@/views/warehouse/stockLocations/StockLocation.vue';

  export default defineComponent({
    name: 'MobileSlideTask',
    components: { StockLocation },
    setup() {
      return { router };
    },
  });
</script>

<style scoped>
  .mobile-slide-task {
    display: flex;
    flex-direction: column;
    min-height: 100vh;
    background: #f0f2f5;
  }

  .mobile-slide-task-header {
    flex-shrink: 0;
    border: 1px solid rgb(235, 237, 240);
  }

  .mobile-slide-task-body {
    flex: 1;
    overflow: auto;
    -webkit-overflow-scrolling: touch;
  }

  .mobile-slide-task-body :deep(.stock-location-page) {
    margin: 8px;
    min-height: auto;
    padding: 12px 10px 20px;
  }
</style>
