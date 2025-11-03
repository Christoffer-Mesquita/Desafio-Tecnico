import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { tarefasApi } from '@/services/api';
import type {
  Tarefa,
  CreateTarefaDto,
  UpdateTarefaDto,
  UpdateTarefaStatusDto,
  TarefaFilterDto,
} from '@/types';

export const useTarefasStore = defineStore('tarefas', () => {
  const tarefas = ref<Tarefa[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);
  const filters = ref<TarefaFilterDto>({});
  const sortBy = ref<'dataPrazo' | 'prioridade' | 'titulo'>('dataPrazo');
  const sortOrder = ref<'asc' | 'desc'>('asc');

  const tarefasFiltradas = computed(() => {
    // Garantir que temos apenas tarefas válidas (com propriedade 'titulo')
    let resultado = tarefas.value.filter((t: any) => t && t.titulo !== undefined);
    
    console.log('Tarefas filtradas - total:', resultado.length);
    console.log('Primeira tarefa:', resultado[0]);

    // Aplicar ordenação
    resultado.sort((a, b) => {
      let aValue: any;
      let bValue: any;

      if (sortBy.value === 'dataPrazo') {
        aValue = a.dataPrazo ? new Date(a.dataPrazo).getTime() : 0;
        bValue = b.dataPrazo ? new Date(b.dataPrazo).getTime() : 0;
      } else if (sortBy.value === 'prioridade') {
        aValue = a.prioridade;
        bValue = b.prioridade;
      } else {
        aValue = a.titulo.toLowerCase();
        bValue = b.titulo.toLowerCase();
      }

      if (sortOrder.value === 'asc') {
        return aValue > bValue ? 1 : -1;
      } else {
        return aValue < bValue ? 1 : -1;
      }
    });

    return resultado;
  });

  const tarefasAtrasadas = computed(() =>
    tarefas.value.filter((t) => t.estaVencida && t.status !== 'Concluida')
  );

  const fetchTarefas = async (filterParams?: TarefaFilterDto) => {
    loading.value = true;
    error.value = null;
    try {
      const params = filterParams || filters.value;
      const data = await tarefasApi.getAll(params);
      console.log('Tarefas recebidas da API:', data);
      console.log('Tipo do primeiro item:', data[0]?.titulo ? 'Tarefa' : 'Outro');
      tarefas.value = data || [];
      console.log('Tarefas após atribuição:', tarefas.value);
    } catch (err: any) {
      console.error('Erro ao buscar tarefas:', err);
      error.value = err.message || 'Erro ao carregar tarefas';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const fetchTarefa = async (id: number) => {
    loading.value = true;
    error.value = null;
    try {
      return await tarefasApi.getById(id);
    } catch (err: any) {
      error.value = err.message || 'Erro ao carregar tarefa';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const createTarefa = async (data: CreateTarefaDto) => {
    loading.value = true;
    error.value = null;
    try {
      const novaTarefa = await tarefasApi.create(data);
      tarefas.value.push(novaTarefa);
      return novaTarefa;
    } catch (err: any) {
      error.value = err.message || 'Erro ao criar tarefa';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const updateTarefa = async (id: number, data: UpdateTarefaDto) => {
    loading.value = true;
    error.value = null;
    try {
      const tarefaAtualizada = await tarefasApi.update(id, data);
      const index = tarefas.value.findIndex((t) => t.id === id);
      if (index !== -1) {
        tarefas.value[index] = tarefaAtualizada;
      }
      return tarefaAtualizada;
    } catch (err: any) {
      error.value = err.message || 'Erro ao atualizar tarefa';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const updateStatus = async (id: number, status: string) => {
    loading.value = true;
    error.value = null;
    try {
      const tarefaAtualizada = await tarefasApi.updateStatus(id, { status });
      const index = tarefas.value.findIndex((t) => t.id === id);
      if (index !== -1) {
        tarefas.value[index] = tarefaAtualizada;
      }
      return tarefaAtualizada;
    } catch (err: any) {
      error.value = err.message || 'Erro ao atualizar status';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const deleteTarefa = async (id: number) => {
    loading.value = true;
    error.value = null;
    try {
      await tarefasApi.delete(id);
      tarefas.value = tarefas.value.filter((t) => t.id !== id);
    } catch (err: any) {
      error.value = err.message || 'Erro ao excluir tarefa';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const setFilters = (newFilters: TarefaFilterDto) => {
    filters.value = { ...filters.value, ...newFilters };
  };

  const setSort = (by: 'dataPrazo' | 'prioridade' | 'titulo', order: 'asc' | 'desc') => {
    sortBy.value = by;
    sortOrder.value = order;
  };

  return {
    tarefas,
    loading,
    error,
    filters,
    sortBy,
    sortOrder,
    tarefasFiltradas,
    tarefasAtrasadas,
    fetchTarefas,
    fetchTarefa,
    createTarefa,
    updateTarefa,
    updateStatus,
    deleteTarefa,
    setFilters,
    setSort,
  };
});

