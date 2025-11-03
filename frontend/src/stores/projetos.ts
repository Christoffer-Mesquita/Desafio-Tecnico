import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { projetosApi } from '@/services/api';
import type { Projeto, CreateProjetoDto, UpdateProjetoDto } from '@/types';

export const useProjetosStore = defineStore('projetos', () => {
  const projetos = ref<Projeto[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const projetosAtivos = computed(() =>
    projetos.value.filter((p) => p.status === 'Ativo')
  );

  const fetchProjetos = async () => {
    loading.value = true;
    error.value = null;
    try {
      const data = await projetosApi.getAll();
      console.log('Projetos recebidos:', data);
      projetos.value = data || [];
      console.log('Projetos após atribuição:', projetos.value);
    } catch (err: any) {
      console.error('Erro ao buscar projetos:', err);
      error.value = err.response?.data?.message || err.message || 'Erro ao carregar projetos';
      projetos.value = [];
    } finally {
      loading.value = false;
    }
  };

  const fetchProjeto = async (id: number) => {
    loading.value = true;
    error.value = null;
    try {
      return await projetosApi.getById(id);
    } catch (err: any) {
      error.value = err.message || 'Erro ao carregar projeto';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const createProjeto = async (data: CreateProjetoDto) => {
    loading.value = true;
    error.value = null;
    try {
      const novoProjeto = await projetosApi.create(data);
      projetos.value.push(novoProjeto);
      return novoProjeto;
    } catch (err: any) {
      error.value = err.message || 'Erro ao criar projeto';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const updateProjeto = async (id: number, data: UpdateProjetoDto) => {
    loading.value = true;
    error.value = null;
    try {
      const projetoAtualizado = await projetosApi.update(id, data);
      const index = projetos.value.findIndex((p) => p.id === id);
      if (index !== -1) {
        projetos.value[index] = projetoAtualizado;
      }
      return projetoAtualizado;
    } catch (err: any) {
      error.value = err.message || 'Erro ao atualizar projeto';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const deleteProjeto = async (id: number) => {
    loading.value = true;
    error.value = null;
    try {
      await projetosApi.delete(id);
      projetos.value = projetos.value.filter((p) => p.id !== id);
    } catch (err: any) {
      error.value = err.message || 'Erro ao excluir projeto';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  return {
    projetos,
    loading,
    error,
    projetosAtivos,
    fetchProjetos,
    fetchProjeto,
    createProjeto,
    updateProjeto,
    deleteProjeto,
  };
});

