<template>
  <div>
    <div class="flex justify-between items-center mb-8">
      <div>
        <h1 class="text-4xl font-extrabold text-gray-900 mb-2">Tarefas</h1>
        <p class="text-gray-500">Visualize e gerencie todas as suas tarefas</p>
      </div>
      <router-link to="/tarefas/nova" class="btn btn-primary flex items-center gap-2">
        <IconWrapper name="plus" class="w-5 h-5" />
        <span>Nova Tarefa</span>
      </router-link>
    </div>

    <!-- Filtros -->
    <div class="card mb-6">
      <div class="flex items-center gap-2 mb-1">
        <IconWrapper name="search" class="w-5 h-5 text-blue-600" />
        <h2 class="text-xl font-bold">Filtros</h2>
      </div>
      <p class="text-sm text-gray-500 mb-4">Filtre suas tarefas para encontrar o que precisa</p>
      <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
        <div>
          <label class="label">Projeto</label>
          <select v-model="filters.projetoId" class="input" @change="applyFilters">
            <option :value="undefined">Todos</option>
            <option v-for="p in projetos" :key="p.id" :value="p.id">
              {{ p.nome }}
            </option>
          </select>
        </div>
        <div>
          <label class="label">Status</label>
          <select v-model="filters.status" class="input" @change="applyFilters">
            <option :value="undefined">Todos</option>
            <option value="Pendente">Pendente</option>
            <option value="EmAndamento">Em Andamento</option>
            <option value="Concluida">Concluída</option>
            <option value="Cancelada">Cancelada</option>
          </select>
        </div>
        <div>
          <label class="label">Responsável</label>
          <input
            v-model="filters.responsavel"
            type="text"
            class="input"
            placeholder="Digite o nome..."
            @input="applyFilters"
          />
        </div>
        <div>
          <label class="label">Prazo</label>
          <input
            v-model="filters.dataPrazoFim"
            type="date"
            class="input"
            @change="applyFilters"
          />
        </div>
      </div>
      <button @click="clearFilters" class="btn btn-secondary mt-4">
        Limpar Filtros
      </button>
    </div>

    <!-- Ordenação -->
    <div class="flex items-center gap-4 mb-6">
      <div class="flex items-center gap-2">
        <span class="text-sm font-medium text-gray-700">Ordenar por:</span>
        <select v-model="sortBy" class="input w-48 text-sm" @change="applySort">
          <option value="dataPrazo">Data Prazo</option>
          <option value="prioridade">Prioridade</option>
          <option value="titulo">Título</option>
        </select>
      </div>
      <button @click="toggleSortOrder" class="btn btn-secondary px-4 flex items-center gap-2" :title="sortOrder === 'asc' ? 'Ordem crescente' : 'Ordem decrescente'">
        <IconWrapper :name="sortOrder === 'asc' ? 'up' : 'down'" class="w-4 h-4" />
        <span>{{ sortOrder === 'asc' ? 'Crescente' : 'Decrescente' }}</span>
      </button>
    </div>

    <div v-if="loading" class="text-center py-12">
      <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
    </div>

    <div v-else-if="error" class="card bg-red-50 border border-red-200">
      <p class="text-red-800">{{ error }}</p>
    </div>

    <div v-else-if="tarefasFiltradas.length === 0" class="text-center py-20">
      <IconWrapper name="tarefas" class="w-16 h-16 mx-auto text-gray-400 mb-4" />
      <p class="text-gray-500 font-medium mb-2">Nenhuma tarefa encontrada</p>
      <p class="text-sm text-gray-400 mb-6">Ajuste seus filtros ou crie uma nova tarefa.</p>
      <router-link to="/tarefas/nova" class="btn btn-primary inline-flex items-center gap-2">
        <IconWrapper name="plus" class="w-5 h-5" />
        <span>Criar Primeira Tarefa</span>
      </router-link>
    </div>

    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      <TarefaCard
        v-for="tarefa in tarefasFiltradas"
        :key="tarefa.id"
        :tarefa="tarefa"
        @delete="handleDelete"
        @status-change="handleStatusChange"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { storeToRefs } from 'pinia';
import { useTarefasStore } from '@/stores/tarefas';
import { useProjetosStore } from '@/stores/projetos';
import TarefaCard from '@/components/TarefaCard.vue';
import IconWrapper from '@/components/IconWrapper.vue';
import { useConfirm } from '@/composables/useConfirm';
import { notify } from '@/composables/useNotifications';
import type { TarefaFilterDto } from '@/types';

const tarefasStore = useTarefasStore();
const projetosStore = useProjetosStore();
const confirmModal = useConfirm();

const { tarefasFiltradas, loading, error, sortBy: storeSortBy, sortOrder: storeSortOrder } = storeToRefs(tarefasStore);
const { fetchTarefas, deleteTarefa, updateStatus, setFilters, setSort } = tarefasStore;

const sortBy = computed({
  get: () => storeSortBy.value,
  set: (value) => setSort(value, storeSortOrder.value),
});

const sortOrder = computed({
  get: () => storeSortOrder.value,
  set: (value) => setSort(storeSortBy.value, value),
});

const { projetos } = storeToRefs(projetosStore);
const { fetchProjetos } = projetosStore;

const filters = ref<TarefaFilterDto>({});

const applyFilters = () => {
  setFilters(filters.value);
  fetchTarefas(filters.value);
};

const clearFilters = () => {
  filters.value = {};
  applyFilters();
};

const toggleSortOrder = () => {
  const newOrder = storeSortOrder.value === 'asc' ? 'desc' : 'asc';
  setSort(storeSortBy.value, newOrder);
};

const applySort = () => {
  setSort(storeSortBy.value, storeSortOrder.value);
};

const handleDelete = async (id: number) => {
  const tarefa = tarefasFiltradas.value.find((t) => t.id === id);
  const confirmed = await confirmModal.confirm({
    title: 'Excluir Tarefa',
    message: 'Tem certeza que deseja excluir esta tarefa?',
    details: tarefa ? `A tarefa "${tarefa.titulo}" será permanentemente excluída.` : undefined,
    confirmText: 'Excluir',
    cancelText: 'Cancelar',
    type: 'danger',
  });

  if (confirmed) {
    confirmModal.setLoading(true);
    try {
      await deleteTarefa(id);
      notify.success('Tarefa Excluída', 'A tarefa foi excluída com sucesso.');
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro ao excluir tarefa';
      notify.error('Erro ao Excluir', errorMessage);
    } finally {
      confirmModal.setLoading(false);
      confirmModal.handleConfirm();
    }
  }
};

const handleStatusChange = async (id: number, status: string) => {
  try {
    await updateStatus(id, status);
    notify.success('Status Atualizado', 'O status da tarefa foi atualizado com sucesso.');
  } catch (err: any) {
    const errorMessage = err.response?.data?.message || err.message || 'Erro ao atualizar status';
    notify.error('Erro ao Atualizar', errorMessage);
  }
};

onMounted(() => {
  fetchProjetos();
  fetchTarefas();
});
</script>

