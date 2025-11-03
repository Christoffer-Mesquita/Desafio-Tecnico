<template>
  <div class="min-h-screen">
    <Layout>
      <router-view />
    </Layout>
    <NotificationToast />
    <ConfirmModal
      :is-open="confirmModal.isOpen.value"
      :title="confirmModal.options.value.title"
      :message="confirmModal.options.value.message"
      :details="confirmModal.options.value.details"
      :confirm-text="confirmModal.options.value.confirmText"
      :cancel-text="confirmModal.options.value.cancelText"
      :type="confirmModal.options.value.type"
      :loading="confirmModal.loading.value"
      @confirm="confirmModal.handleConfirm"
      @cancel="confirmModal.handleCancel"
    />
  </div>
</template>

<script setup lang="ts">
import Layout from '@/components/Layout.vue';
import NotificationToast from '@/components/NotificationToast.vue';
import ConfirmModal from '@/components/ConfirmModal.vue';
import { useConfirm } from '@/composables/useConfirm';

const confirmModal = useConfirm();
</script>
