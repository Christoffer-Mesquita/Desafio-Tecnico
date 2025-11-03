<template>
  <div class="card card-hover group relative overflow-hidden" :class="{ 'border-l-4 border-red-500 shadow-red-100': tarefa.estaVencida }">
    <div v-if="tarefa.estaVencida" class="absolute top-0 right-0 w-24 h-24 bg-gradient-to-br from-red-50 to-pink-50 rounded-full -mr-12 -mt-12 opacity-50"></div>
    <div class="relative z-10">
      <div class="flex justify-between items-start mb-4">
        <div class="flex-1">
          <h3 class="text-lg font-bold text-gray-900 mb-1 group-hover:text-blue-600 transition-colors">{{ tarefa.titulo }}</h3>
          <p v-if="tarefa.projetoNome" class="text-sm text-gray-600 mt-1 flex items-center gap-2">
            <span class="w-5 h-5 bg-blue-100 rounded flex items-center justify-center">
              <IconWrapper name="projetos" class="w-3 h-3 text-blue-600" />
            </span>
            <span class="font-medium">{{ tarefa.projetoNome }}</span>
          </p>
        </div>
        <div class="flex items-center gap-2">
          <span v-if="tarefa.estaVencida" class="badge badge-danger animate-pulse flex items-center gap-1">
            <IconWrapper name="warning" class="w-4 h-4" />
            <span>Atrasada</span>
          </span>
          <span :class="statusBadgeClass">{{ statusLabel }}</span>
        </div>
      </div>

      <p v-if="tarefa.descricao" class="text-gray-600 mb-5 line-clamp-2 text-sm leading-relaxed">
        {{ tarefa.descricao }}
      </p>

      <div class="grid grid-cols-2 gap-3 mb-5 bg-gray-50 rounded-xl p-4 text-sm">
        <div class="flex items-center">
          <div class="w-8 h-8 bg-purple-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="user" class="w-4 h-4 text-purple-600" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Responsável</p>
            <p class="font-semibold text-gray-900">{{ tarefa.responsavel }}</p>
          </div>
        </div>
        <div class="flex items-center">
          <div class="w-8 h-8 rounded-lg flex items-center justify-center mr-3" :class="prioridadeBgClass">
            <IconWrapper name="priority" class="w-4 h-4" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Prioridade</p>
            <p class="font-semibold" :class="prioridadeClass">{{ prioridadeLabel }}</p>
          </div>
        </div>
        <div v-if="tarefa.dataPrazo" class="flex items-center">
          <div class="w-8 h-8 bg-orange-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="calendar" class="w-4 h-4 text-orange-600" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Prazo</p>
            <p class="font-semibold text-gray-900">{{ formatDate(tarefa.dataPrazo) }}</p>
          </div>
        </div>
        <div v-if="tarefa.dataConclusao" class="flex items-center">
          <div class="w-8 h-8 bg-green-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="check" class="w-4 h-4 text-green-600" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Concluída</p>
            <p class="font-semibold text-gray-900">{{ formatDate(tarefa.dataConclusao) }}</p>
          </div>
        </div>
      </div>

      <div class="flex gap-3">
        <select
          v-model="localStatus"
          @change="handleStatusChange"
          class="input flex-1 text-sm font-medium"
        >
          <option value="Pendente">Pendente</option>
          <option value="EmAndamento">Em Andamento</option>
          <option value="Concluida">Concluída</option>
          <option value="Cancelada">Cancelada</option>
        </select>
        <router-link
          :to="`/tarefas/${tarefa.id}/editar`"
          class="btn btn-secondary text-sm px-4"
          title="Editar tarefa"
        >
          <IconWrapper name="edit" class="w-4 h-4" />
        </router-link>
        <button
          @click="$emit('delete', tarefa.id)"
          class="btn btn-danger text-sm px-4"
          title="Excluir tarefa"
        >
          <IconWrapper name="delete" class="w-4 h-4" />
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue';
import type { Tarefa } from '@/types';
import IconWrapper from './IconWrapper.vue';

const props = defineProps<{
  tarefa: Tarefa;
}>();

const emit = defineEmits<{
  delete: [id: number];
  'status-change': [id: number, status: string];
}>();

const localStatus = ref(props.tarefa.status);

watch(() => props.tarefa.status, (newStatus) => {
  localStatus.value = newStatus;
});

const statusLabel = computed(() => {
  const labels: Record<string, string> = {
    Pendente: 'Pendente',
    EmAndamento: 'Em Andamento',
    Concluida: 'Concluída',
    Cancelada: 'Cancelada',
  };
  return labels[props.tarefa.status] || props.tarefa.status;
});

const statusBadgeClass = computed(() => {
  const status = props.tarefa.status;
  if (status === 'Concluida') return 'badge badge-success';
  if (status === 'EmAndamento') return 'badge badge-info';
  if (status === 'Cancelada') return 'badge badge-warning';
  return 'badge badge-warning';
});

const prioridadeLabel = computed(() => {
  const labels: Record<number, string> = {
    1: 'Baixa',
    2: 'Média',
    3: 'Alta',
    4: 'Urgente',
  };
  return labels[props.tarefa.prioridade] || 'Baixa';
});

const prioridadeClass = computed(() => {
  const priority = props.tarefa.prioridade;
  if (priority === 4) return 'text-red-600';
  if (priority === 3) return 'text-orange-600';
  if (priority === 2) return 'text-yellow-600';
  return 'text-gray-600';
});

const prioridadeBgClass = computed(() => {
  const priority = props.tarefa.prioridade;
  if (priority === 4) return 'bg-red-100 text-red-600';
  if (priority === 3) return 'bg-orange-100 text-orange-600';
  if (priority === 2) return 'bg-yellow-100 text-yellow-600';
  return 'bg-gray-100 text-gray-600';
});

const handleStatusChange = () => {
  emit('status-change', props.tarefa.id, localStatus.value);
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('pt-BR');
};
</script>

