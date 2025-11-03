<template>
  <component :is="iconComponent" :class="iconClass" />
</template>

<script setup lang="ts">
import { computed, h } from 'vue';
import {
  ChartBarIcon,
  FolderIcon,
  CheckCircleIcon,
  PlusIcon,
  PencilIcon,
  TrashIcon,
  ArrowLeftIcon,
  CalendarIcon,
  UserIcon,
  ClockIcon,
  ExclamationTriangleIcon,
  XMarkIcon,
  Bars3Icon,
  MagnifyingGlassIcon,
  ArrowUpIcon,
  ArrowDownIcon,
  CheckBadgeIcon,
  BoltIcon,
  InformationCircleIcon,
} from '@heroicons/vue/24/outline';
import {
  ChartBarIcon as ChartBarSolid,
  FolderIcon as FolderSolid,
  CheckCircleIcon as CheckCircleSolid,
} from '@heroicons/vue/24/solid';

const props = defineProps<{
  name: string;
  class?: string;
  solid?: boolean;
}>();

const iconMap: Record<string, any> = {
  dashboard: ChartBarIcon,
  dashboardSolid: ChartBarSolid,
  projetos: FolderIcon,
  projetosSolid: FolderSolid,
  tarefas: CheckCircleIcon,
  tarefasSolid: CheckCircleSolid,
  plus: PlusIcon,
  edit: PencilIcon,
  delete: TrashIcon,
  back: ArrowLeftIcon,
  calendar: CalendarIcon,
  user: UserIcon,
  clock: ClockIcon,
  warning: ExclamationTriangleIcon,
  close: XMarkIcon,
  menu: Bars3Icon,
  search: MagnifyingGlassIcon,
  up: ArrowUpIcon,
  down: ArrowDownIcon,
  check: CheckBadgeIcon,
  priority: BoltIcon,
  info: InformationCircleIcon,
};

const iconComponent = computed(() => {
  const iconName = props.solid && iconMap[`${props.name}Solid`] 
    ? `${props.name}Solid` 
    : props.name;
  return iconMap[iconName] || iconMap[props.name] || null;
});

const iconClass = computed(() => {
  return props.class || 'w-5 h-5';
});
</script>

