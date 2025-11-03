<template>
  <div class="card card-hover group relative overflow-hidden">
    <div class="absolute top-0 right-0 w-32 h-32 bg-gradient-to-br from-blue-50 to-indigo-50 rounded-full -mr-16 -mt-16 opacity-50"></div>
    <div class="relative z-10">
      <div class="flex justify-between items-start mb-4">
        <div class="flex-1">
          <h3 class="text-xl font-bold text-gray-900 mb-1 group-hover:text-blue-600 transition-colors">{{ projeto.nome }}</h3>
          <span :class="statusBadgeClass">{{ projeto.status }}</span>
        </div>
      </div>

      <p v-if="projeto.descricao" class="text-gray-600 mb-5 line-clamp-2 text-sm leading-relaxed">
        {{ projeto.descricao }}
      </p>

      <div class="space-y-3 mb-5 bg-gray-50 rounded-xl p-4">
        <div class="flex items-center text-sm">
          <div class="w-8 h-8 bg-blue-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="calendar" class="w-4 h-4 text-blue-600" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Período</p>
            <p class="font-semibold text-gray-900">{{ formatDate(projeto.dataInicio) }}</p>
          </div>
        </div>
        <div v-if="projeto.responsavel" class="flex items-center text-sm">
          <div class="w-8 h-8 bg-indigo-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="user" class="w-4 h-4 text-indigo-600" />
          </div>
          <div>
            <p class="text-xs text-gray-500">Responsável</p>
            <p class="font-semibold text-gray-900">{{ projeto.responsavel }}</p>
          </div>
        </div>
        <div class="flex items-center text-sm">
          <div class="w-8 h-8 bg-green-100 rounded-lg flex items-center justify-center mr-3">
            <IconWrapper name="check" class="w-4 h-4 text-green-600" />
          </div>
          <div class="flex-1">
            <p class="text-xs text-gray-500">Progresso</p>
            <div class="flex items-center gap-2 mt-1">
              <div class="flex-1 bg-gray-200 rounded-full h-2 overflow-hidden">
                <div 
                  class="h-full bg-gradient-to-r from-green-500 to-emerald-500 rounded-full transition-all duration-500"
                  :style="{ width: `${progressPercentage}%` }"
                ></div>
              </div>
              <span class="text-xs font-bold text-gray-700">{{ projeto.tarefasConcluidas }}/{{ projeto.totalTarefas }}</span>
            </div>
          </div>
        </div>
      </div>

      <div class="flex gap-3">
        <router-link
          :to="`/projetos/${projeto.id}/editar`"
          class="btn btn-secondary flex-1 text-center text-sm flex items-center justify-center gap-2"
        >
          <IconWrapper name="edit" class="w-4 h-4" />
          <span>Editar</span>
        </router-link>
        <button
          @click="$emit('delete', projeto.id)"
          class="btn btn-danger flex-1 text-sm flex items-center justify-center gap-2"
        >
          <IconWrapper name="delete" class="w-4 h-4" />
          <span>Excluir</span>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import type { Projeto } from '@/types';
import IconWrapper from './IconWrapper.vue';

const props = defineProps<{
  projeto: Projeto;
}>();

defineEmits<{
  delete: [id: number];
}>();

const statusBadgeClass = computed(() => {
  const status = props.projeto.status.toLowerCase();
  if (status === 'ativo') return 'badge badge-success';
  if (status === 'concluído') return 'badge badge-info';
  return 'badge badge-warning';
});

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('pt-BR');
};

const progressPercentage = computed(() => {
  if (props.projeto.totalTarefas === 0) return 0;
  return Math.round((props.projeto.tarefasConcluidas / props.projeto.totalTarefas) * 100);
});
</script>

