<template>
  <div>
    <div class="flex justify-between items-center mb-8">
      <div>
        <h1 class="text-4xl font-extrabold text-gray-900 mb-2">Dashboard</h1>
        <p class="text-gray-500">Visão geral do seu trabalho</p>
      </div>
      <button @click="refresh" class="btn btn-primary flex items-center gap-2" :disabled="loading">
        <IconWrapper v-if="!loading" name="clock" class="w-5 h-5" />
        <IconWrapper v-else name="clock" class="w-5 h-5 animate-spin" />
        <span>{{ loading ? 'Carregando...' : 'Atualizar' }}</span>
      </button>
    </div>

    <div v-if="loading" class="text-center py-20">
      <div class="inline-block animate-spin rounded-full h-16 w-16 border-4 border-blue-200 border-t-blue-600"></div>
      <p class="mt-6 text-gray-600 font-medium">Carregando métricas...</p>
    </div>

    <div v-else-if="error" class="card bg-red-50 border-2 border-red-300 rounded-xl p-6">
      <div class="flex items-center gap-3">
        <IconWrapper name="warning" class="w-6 h-6 text-red-600" />
        <div>
          <p class="font-semibold text-red-800 mb-1">Erro ao carregar métricas</p>
          <p class="text-sm text-red-700">{{ error }}</p>
          <button @click="refresh" class="mt-3 text-sm text-red-600 hover:text-red-800 underline">
            Tentar novamente
          </button>
        </div>
      </div>
    </div>

    <div v-else-if="!metricas" class="text-center py-20">
      <IconWrapper name="dashboard" class="w-16 h-16 mx-auto text-gray-400 mb-4" />
      <p class="text-gray-500 font-medium">Nenhuma métrica disponível</p>
      <p class="text-sm text-gray-400 mt-2">Clique em "Atualizar" para buscar as métricas</p>
    </div>

    <div v-else class="space-y-6">
      <!-- Cards de Métricas -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <MetricCard
          title="Tarefas Atrasadas"
          :value="metricas.tarefasAtrasadas"
          icon="⚠️"
          icon-name="warning"
          color="danger"
        />
        <MetricCard
          title="Taxa de Conclusão"
          :value="`${metricas.taxaConclusao.toFixed(1)}%`"
          icon="📈"
          icon-name="dashboard"
          color="success"
        />
        <MetricCard
          title="Concluídas no Prazo"
          :value="metricas.tarefasConcluidasNoPrazo"
          icon="✅"
          icon-name="check"
          color="success"
        />
        <MetricCard
          title="Total de Tarefas"
          :value="totalTarefas"
          icon="📋"
          icon-name="tarefas"
          color="info"
        />
      </div>

      <!-- Gráfico de Status -->
      <div class="card">
        <div class="flex items-center justify-between mb-6">
          <div>
            <h2 class="text-2xl font-bold text-gray-900 mb-1">Tarefas por Status</h2>
            <p class="text-sm text-gray-500">Distribuição de tarefas por status atual</p>
          </div>
        </div>
        <StatusChart :data="metricas.totalTarefasPorStatus" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, computed } from 'vue';
import { storeToRefs } from 'pinia';
import { useDashboardStore } from '@/stores/dashboard';
import MetricCard from '@/components/MetricCard.vue';
import StatusChart from '@/components/StatusChart.vue';
import IconWrapper from '@/components/IconWrapper.vue';

const dashboardStore = useDashboardStore();
const { metricas, loading, error } = storeToRefs(dashboardStore);
const { fetchMetricas } = dashboardStore;

const totalTarefas = computed(() => {
  if (!metricas.value) return 0;
  return Object.values(metricas.value.totalTarefasPorStatus).reduce((a, b) => a + b, 0);
});

const refresh = () => {
  fetchMetricas();
};

onMounted(() => {
  console.log('Dashboard mounted - buscando métricas...');
  fetchMetricas();
});
</script>

