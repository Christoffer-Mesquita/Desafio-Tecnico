<template>
  <transition-group
    name="toast"
    tag="div"
    class="fixed top-4 right-4 z-50 space-y-2"
  >
    <div
      v-for="notification in notifications"
      :key="notification.id"
      class="card min-w-80 max-w-md shadow-2xl"
      :class="notificationClass(notification.type)"
    >
      <div class="flex items-center gap-3">
        <IconWrapper :name="notificationIconName(notification.type)" class="w-6 h-6 flex-shrink-0" />
        <div class="flex-1">
          <p class="font-semibold text-sm">{{ notification.title }}</p>
          <p class="text-xs text-gray-600 mt-1">{{ notification.message }}</p>
        </div>
        <button
          @click="removeNotification(notification.id)"
          class="text-gray-400 hover:text-gray-600 flex-shrink-0"
        >
          <IconWrapper name="close" class="w-5 h-5" />
        </button>
      </div>
    </div>
  </transition-group>
</template>

<script setup lang="ts">
import IconWrapper from './IconWrapper.vue';
import { useNotifications } from '@/composables/useNotifications';

const { notifications, removeNotification } = useNotifications();

const notificationClass = (type: string) => {
  const classes = {
    success: 'border-l-4 border-green-500 bg-green-50',
    error: 'border-l-4 border-red-500 bg-red-50',
    warning: 'border-l-4 border-yellow-500 bg-yellow-50',
    info: 'border-l-4 border-blue-500 bg-blue-50',
  };
  return classes[type as keyof typeof classes] || classes.info;
};

const notificationIconName = (type: string) => {
  const icons = {
    success: 'check',
    error: 'close',
    warning: 'warning',
    info: 'info',
  };
  return icons[type as keyof typeof icons] || 'info';
};
</script>

<style scoped>
.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}

.toast-enter-from {
  opacity: 0;
  transform: translateX(100%);
}

.toast-leave-to {
  opacity: 0;
  transform: translateX(100%);
}
</style>

