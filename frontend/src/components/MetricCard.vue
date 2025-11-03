<template>
  <div class="card card-hover group">
    <div class="flex items-center justify-between">
      <div class="flex-1">
        <p class="text-xs font-semibold text-gray-500 uppercase tracking-wider mb-2">{{ title }}</p>
        <p class="text-4xl font-extrabold mb-1" :class="colorClass">{{ value }}</p>
        <div class="h-1 w-16 rounded-full mt-3" :class="gradientClass"></div>
      </div>
      <div class="w-16 h-16 rounded-2xl flex items-center justify-center shadow-lg" :class="iconBgClass">
        <IconWrapper v-if="iconName" :name="iconName" class="w-8 h-8" />
        <span v-else class="text-3xl">{{ icon }}</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';

import IconWrapper from './IconWrapper.vue';

const props = defineProps<{
  title: string;
  value: string | number;
  icon: string;
  iconName?: string;
  color?: 'success' | 'danger' | 'warning' | 'info';
}>();

const colorClass = computed(() => {
  const colors = {
    success: 'text-green-600',
    danger: 'text-red-600',
    warning: 'text-amber-600',
    info: 'text-blue-600',
  };
  return colors[props.color || 'info'];
});

const gradientClass = computed(() => {
  const gradients = {
    success: 'bg-gradient-to-r from-green-400 to-emerald-500',
    danger: 'bg-gradient-to-r from-red-400 to-pink-500',
    warning: 'bg-gradient-to-r from-amber-400 to-yellow-500',
    info: 'bg-gradient-to-r from-blue-400 to-indigo-500',
  };
  return gradients[props.color || 'info'];
});

const iconBgClass = computed(() => {
  const backgrounds = {
    success: 'bg-gradient-to-br from-green-100 to-emerald-100',
    danger: 'bg-gradient-to-br from-red-100 to-pink-100',
    warning: 'bg-gradient-to-br from-amber-100 to-yellow-100',
    info: 'bg-gradient-to-br from-blue-100 to-indigo-100',
  };
  return backgrounds[props.color || 'info'];
});
</script>

