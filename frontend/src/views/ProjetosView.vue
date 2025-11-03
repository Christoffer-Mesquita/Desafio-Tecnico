<template>
  <div>
    <div class="flex justify-between items-center mb-8">
      <div>
        <h1 class="text-4xl font-extrabold text-gray-900 mb-2">Projetos</h1>
        <p class="text-gray-500">Gerencie seus projetos e acompanhe o progresso</p>
      </div>
      <router-link to="/projetos/novo" class="btn btn-primary flex items-center gap-2">
        <IconWrapper name="plus" class="w-5 h-5" />
        <span>Novo Projeto</span>
      </router-link>
    </div>

    <div v-if="loading" class="text-center py-12">
      <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
    </div>

    <div v-else-if="error" class="card bg-red-50 border-2 border-red-300 rounded-xl p-6">
      <div class="flex items-center gap-3">
        <IconWrapper name="warning" class="w-6 h-6 text-red-600" />
        <div>
          <p class="font-semibold text-red-800 mb-1">Erro ao carregar projetos</p>
          <p class="text-sm text-red-700">{{ error }}</p>
          <button @click="fetchProjetos" class="mt-3 text-sm text-red-600 hover:text-red-800 underline">
            Tentar novamente
          </button>
        </div>
      </div>
    </div>

    <div v-else-if="projetos.length === 0" class="text-center py-20">
      <IconWrapper name="projetos" class="w-16 h-16 mx-auto text-gray-400 mb-4" />
      <p class="text-gray-500 font-medium mb-2">Nenhum projeto encontrado</p>
      <p class="text-sm text-gray-400 mb-6">Comece criando seu primeiro projeto!</p>
      <router-link to="/projetos/novo" class="btn btn-primary inline-flex items-center gap-2">
        <IconWrapper name="plus" class="w-5 h-5" />
        <span>Criar Primeiro Projeto</span>
      </router-link>
    </div>

    <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      <ProjetoCard
        v-for="projeto in projetos"
        :key="projeto.id"
        :projeto="projeto"
        @delete="handleDelete"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { storeToRefs } from 'pinia';
import { useProjetosStore } from '@/stores/projetos';
import ProjetoCard from '@/components/ProjetoCard.vue';
import IconWrapper from '@/components/IconWrapper.vue';
import { useConfirm } from '@/composables/useConfirm';
import { notify } from '@/composables/useNotifications';

const projetosStore = useProjetosStore();
const { projetos, loading, error } = storeToRefs(projetosStore);
const { fetchProjetos, deleteProjeto } = projetosStore;
const confirmModal = useConfirm();
const deletingId = ref<number | null>(null);

const handleDelete = async (id: number) => {
  const projeto = projetos.value.find((p) => p.id === id);
  const confirmed = await confirmModal.confirm({
    title: 'Excluir Projeto',
    message: 'Tem certeza que deseja excluir este projeto?',
    details: projeto ? `O projeto "${projeto.nome}" será permanentemente excluído.` : undefined,
    confirmText: 'Excluir',
    cancelText: 'Cancelar',
    type: 'danger',
  });

  if (confirmed) {
    deletingId.value = id;
    confirmModal.setLoading(true);
    try {
      await deleteProjeto(id);
      notify.success('Projeto Excluído', 'O projeto foi excluído com sucesso.');
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro ao excluir projeto';
      notify.error('Erro ao Excluir', errorMessage);
    } finally {
      deletingId.value = null;
      confirmModal.setLoading(false);
      confirmModal.handleConfirm();
    }
  }
};

onMounted(() => {
  fetchProjetos();
});
</script>

