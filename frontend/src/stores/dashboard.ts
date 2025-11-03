import { defineStore } from 'pinia';
import { ref } from 'vue';
import { dashboardApi } from '@/services/api';
import type { DashboardMetricas } from '@/types';

export const useDashboardStore = defineStore('dashboard', () => {
  const metricas = ref<DashboardMetricas | null>(null);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const fetchMetricas = async () => {
    loading.value = true;
    error.value = null;
    try {
      const data = await dashboardApi.getMetricas();
      console.log('Métricas recebidas:', data);
      metricas.value = data;
    } catch (err: any) {
      console.error('Erro ao buscar métricas:', err);
      error.value = err.response?.data?.message || err.message || 'Erro ao carregar métricas';
      metricas.value = null;
    } finally {
      loading.value = false;
    }
  };

  return {
    metricas,
    loading,
    error,
    fetchMetricas,
  };
});

