<template>
  <div class="max-w-2xl mx-auto">
    <div class="mb-6">
      <router-link to="/projetos" class="text-primary-600 hover:text-primary-700 flex items-center gap-2 font-medium">
        <IconWrapper name="back" class="w-5 h-5" />
        <span>Voltar</span>
      </router-link>
    </div>

    <div class="card max-w-3xl">
      <div class="mb-6">
        <div class="flex items-center gap-3 mb-2">
          <IconWrapper :name="isEdit ? 'edit' : 'plus'" class="w-8 h-8 text-blue-600" />
          <h1 class="text-3xl font-extrabold text-gray-900">
            {{ isEdit ? 'Editar Projeto' : 'Novo Projeto' }}
          </h1>
        </div>
        <p class="text-gray-500">{{ isEdit ? 'Atualize as informações do projeto' : 'Preencha os dados para criar um novo projeto' }}</p>
      </div>

      <form @submit.prevent="handleSubmit" class="space-y-6">
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div class="md:col-span-2">
            <label class="label">Nome do Projeto *</label>
            <input
              v-model="form.nome"
              type="text"
              class="input"
              :class="{ 'border-red-500': errors.nome }"
              placeholder="Digite o nome do projeto..."
            />
            <p v-if="errors.nome" class="text-red-600 text-xs mt-1">{{ errors.nome }}</p>
          </div>

          <div class="md:col-span-2">
            <label class="label">Descrição</label>
            <textarea v-model="form.descricao" class="input" rows="4" placeholder="Descreva o projeto..."></textarea>
          </div>

          <div>
            <label class="label">Data de Início *</label>
            <input
              v-model="form.dataInicio"
              type="date"
              class="input"
              :class="{ 'border-red-500': errors.dataInicio }"
            />
            <p v-if="errors.dataInicio" class="text-red-600 text-xs mt-1">{{ errors.dataInicio }}</p>
          </div>
          <div>
            <label class="label">Data de Término</label>
            <input
              v-model="form.dataFim"
              type="date"
              class="input"
              :class="{ 'border-red-500': errors.dataFim }"
            />
            <p v-if="errors.dataFim" class="text-red-600 text-xs mt-1">{{ errors.dataFim }}</p>
          </div>

          <div>
            <label class="label">Status *</label>
            <select
              v-model="form.status"
              class="input"
              :class="{ 'border-red-500': errors.status }"
            >
              <option value="Ativo">Ativo</option>
              <option value="Concluído">Concluído</option>
              <option value="Cancelado">Cancelado</option>
            </select>
            <p v-if="errors.status" class="text-red-600 text-xs mt-1">{{ errors.status }}</p>
          </div>

          <div>
            <label class="label">Responsável</label>
            <input v-model="form.responsavel" type="text" class="input" placeholder="Nome do responsável..." />
          </div>
        </div>

        <div class="flex gap-4 pt-4">
          <button type="submit" class="btn btn-primary flex-1" :disabled="loading">
            {{ loading ? 'Salvando...' : 'Salvar' }}
          </button>
          <router-link to="/projetos" class="btn btn-secondary flex-1 text-center">
            Cancelar
          </router-link>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { storeToRefs } from 'pinia';
import { useProjetosStore } from '@/stores/projetos';
import IconWrapper from '@/components/IconWrapper.vue';
import { notify } from '@/composables/useNotifications';
import type { CreateProjetoDto, UpdateProjetoDto } from '@/types';

const route = useRoute();
const router = useRouter();
const projetosStore = useProjetosStore();
const { loading } = storeToRefs(projetosStore);

const isEdit = computed(() => !!route.params.id);

const form = ref<CreateProjetoDto>({
  nome: '',
  descricao: '',
  dataInicio: new Date().toISOString().split('T')[0] as string,
  dataFim: '',
  status: 'Ativo',
  responsavel: '',
});

const errors = ref<Record<string, string>>({});

const validateForm = (): boolean => {
  errors.value = {};

  if (!form.value.nome || form.value.nome.trim().length === 0) {
    errors.value.nome = 'O nome do projeto é obrigatório';
  }

  if (!form.value.dataInicio) {
    errors.value.dataInicio = 'A data de início é obrigatória';
  }

  if (form.value.dataFim && form.value.dataInicio) {
    const inicio = new Date(form.value.dataInicio);
    const fim = new Date(form.value.dataFim);
    if (fim < inicio) {
      errors.value.dataFim = 'A data de término deve ser posterior à data de início';
    }
  }

  if (!form.value.status) {
    errors.value.status = 'O status é obrigatório';
  }

  return Object.keys(errors.value).length === 0;
};

onMounted(async () => {
  if (isEdit.value) {
    try {
      const projeto = await projetosStore.fetchProjeto(Number(route.params.id));
      form.value = {
        nome: projeto.nome,
        descricao: projeto.descricao || '',
        dataInicio: projeto.dataInicio.split('T')[0] as string,
        dataFim: projeto.dataFim?.split('T')[0] || '',
        status: projeto.status,
        responsavel: projeto.responsavel || '',
      };
    } catch (err: any) {
      notify.error('Erro ao Carregar', 'Não foi possível carregar os dados do projeto.');
      router.push('/projetos');
    }
  }
});

const handleSubmit = async () => {
  if (!validateForm()) {
    notify.warning('Formulário Inválido', 'Por favor, corrija os erros antes de continuar.');
    return;
  }

  try {
    if (isEdit.value) {
      await projetosStore.updateProjeto(Number(route.params.id), form.value as UpdateProjetoDto);
      notify.success('Projeto Atualizado', 'O projeto foi atualizado com sucesso.');
    } else {
      await projetosStore.createProjeto(form.value);
      notify.success('Projeto Criado', 'O projeto foi criado com sucesso.');
    }
    router.push('/projetos');
  } catch (err: any) {
    const errorMessage = err.response?.data?.message || err.message || 'Erro ao salvar projeto';
    notify.error('Erro ao Salvar', errorMessage);
  }
};
</script>

