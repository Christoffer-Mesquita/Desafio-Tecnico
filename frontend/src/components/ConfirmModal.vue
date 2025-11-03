<template>
  <Teleport to="body">
    <Transition name="modal">
      <div
        v-if="isOpen"
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black bg-opacity-50 backdrop-blur-sm"
        @click.self="handleCancel"
      >
        <div class="bg-white rounded-2xl shadow-2xl max-w-md w-full transform transition-all modal-content">
          <!-- Header -->
          <div class="p-6 border-b border-gray-200">
            <div class="flex items-center gap-3">
              <div
                class="w-12 h-12 rounded-full flex items-center justify-center flex-shrink-0"
                :class="iconBgClass"
              >
                <IconWrapper :name="iconName" class="w-6 h-6" :class="iconColorClass" />
              </div>
              <div class="flex-1">
                <h3 class="text-xl font-bold text-gray-900">{{ title }}</h3>
                <p v-if="message" class="text-sm text-gray-600 mt-1">{{ message }}</p>
              </div>
            </div>
          </div>

          <!-- Body -->
          <div v-if="details" class="p-6 border-b border-gray-200">
            <div class="bg-gray-50 rounded-xl p-4">
              <p class="text-sm text-gray-700">{{ details }}</p>
            </div>
          </div>

          <!-- Footer -->
          <div class="p-6 flex gap-3 justify-end">
            <button
              @click="handleCancel"
              class="btn btn-secondary px-6"
              :disabled="loading"
            >
              {{ cancelText }}
            </button>
            <button
              @click="handleConfirm"
              class="btn px-6"
              :class="confirmButtonClass"
              :disabled="loading"
            >
              <IconWrapper v-if="loading" name="clock" class="w-5 h-5 animate-spin mr-2" />
              <span>{{ confirmText }}</span>
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import IconWrapper from './IconWrapper.vue';

const props = defineProps<{
  isOpen: boolean;
  title: string;
  message?: string;
  details?: string;
  confirmText?: string;
  cancelText?: string;
  type?: 'danger' | 'warning' | 'info';
  loading?: boolean;
}>();

const emit = defineEmits<{
  confirm: [];
  cancel: [];
}>();

const iconName = computed(() => {
  if (props.type === 'danger') return 'warning';
  if (props.type === 'warning') return 'warning';
  return 'info';
});

const iconBgClass = computed(() => {
  if (props.type === 'danger') return 'bg-red-100';
  if (props.type === 'warning') return 'bg-yellow-100';
  return 'bg-blue-100';
});

const iconColorClass = computed(() => {
  if (props.type === 'danger') return 'text-red-600';
  if (props.type === 'warning') return 'text-yellow-600';
  return 'text-blue-600';
});

const confirmButtonClass = computed(() => {
  if (props.type === 'danger') return 'btn-danger';
  if (props.type === 'warning') return 'btn-success';
  return 'btn-primary';
});

const handleConfirm = () => {
  if (!props.loading) {
    emit('confirm');
  }
};

const handleCancel = () => {
  if (!props.loading) {
    emit('cancel');
  }
};
</script>

<style scoped>
.modal-enter-active,
.modal-leave-active {
  transition: opacity 0.3s ease;
}

.modal-enter-active .transform,
.modal-leave-active .transform {
  transition: transform 0.3s ease;
}

.modal-enter-from,
.modal-leave-to {
  opacity: 0;
}

.modal-enter-from .modal-content,
.modal-leave-to .modal-content {
  transform: scale(0.95) translateY(-10px);
}
</style>

