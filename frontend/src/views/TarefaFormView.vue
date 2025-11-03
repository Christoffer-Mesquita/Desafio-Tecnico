<template>
  <div class="max-w-2xl mx-auto">
    <div class="mb-6">
      <router-link to="/tarefas" class="text-primary-600 hover:text-primary-700 flex items-center gap-2 font-medium">
        <IconWrapper name="back" class="w-5 h-5" />
        <span>Voltar</span>
      </router-link>
    </div>

    <div class="card max-w-3xl">
      <div class="mb-6">
        <div class="flex items-center gap-3 mb-2">
          <IconWrapper :name="isEdit ? 'edit' : 'plus'" class="w-8 h-8 text-blue-600" />
          <h1 class="text-3xl font-extrabold text-gray-900">
            {{ isEdit ? 'Editar Tarefa' : 'Nova Tarefa' }}
          </h1>
        </div>
        <p class="text-gray-500">{{ isEdit ? 'Atualize as informações da tarefa' : 'Preencha os dados para criar uma nova tarefa' }}</p>
      </div>

      <form @submit.prevent="handleSubmit" class="space-y-6">
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div class="md:col-span-2">
            <label class="label">Título da Tarefa *</label>
            <input
              v-model="form.titulo"
              type="text"
              class="input"
              :class="{ 'border-red-500': errors.titulo }"
              placeholder="Digite o título da tarefa..."
            />
            <p v-if="errors.titulo" class="text-red-600 text-xs mt-1">{{ errors.titulo }}</p>
          </div>

          <div class="md:col-span-2">
            <label class="label">Descrição</label>
            <textarea v-model="form.descricao" class="input" rows="4" placeholder="Descreva a tarefa..."></textarea>
          </div>

          <div>
            <label class="label">Projeto *</label>
            <select
              v-model="form.projetoId"
              class="input"
              :class="{ 'border-red-500': errors.projetoId }"
            >
              <option :value="0">Selecione um projeto...</option>
              <option v-for="p in projetos" :key="p.id" :value="p.id">
                {{ p.nome }}
              </option>
            </select>
            <p v-if="errors.projetoId" class="text-red-600 text-xs mt-1">{{ errors.projetoId }}</p>
          </div>
          <div>
            <label class="label">Status *</label>
            <select
              v-model="form.status"
              class="input"
              :class="{ 'border-red-500': errors.status }"
            >
              <option value="Pendente">Pendente</option>
              <option value="EmAndamento">Em Andamento</option>
              <option value="Concluida">Concluída</option>
            </select>
            <p v-if="errors.status" class="text-red-600 text-xs mt-1">{{ errors.status }}</p>
          </div>

          <div>
            <label class="label">Responsável *</label>
            <input
              v-model="form.responsavel"
              type="text"
              class="input"
              :class="{ 'border-red-500': errors.responsavel }"
              placeholder="Nome do responsável..."
            />
            <p v-if="errors.responsavel" class="text-red-600 text-xs mt-1">{{ errors.responsavel }}</p>
          </div>
          <div>
            <label class="label">Prioridade *</label>
            <select v-model="form.prioridade" class="input">
              <option :value="1">Baixa</option>
              <option :value="2">Média</option>
              <option :value="3">Alta</option>
              <option :value="4">Urgente</option>
            </select>
          </div>

          <div class="md:col-span-2">
            <label class="label">Data de Prazo</label>
            <input
              v-model="form.dataPrazo"
              type="date"
              class="input"
              :class="{ 'border-red-500': errors.dataPrazo }"
            />
            <p v-if="errors.dataPrazo" class="text-red-600 text-xs mt-1">{{ errors.dataPrazo }}</p>
            <p v-else class="text-xs text-gray-500 mt-1">Opcional: defina um prazo para conclusão da tarefa</p>
          </div>
        </div>

        <div class="flex gap-4 pt-4">
          <button type="submit" class="btn btn-primary flex-1" :disabled="loading">
            {{ loading ? 'Salvando...' : 'Salvar' }}
          </button>
          <router-link to="/tarefas" class="btn btn-secondary flex-1 text-center">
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
import { useTarefasStore } from '@/stores/tarefas';
import { useProjetosStore } from '@/stores/projetos';
import IconWrapper from '@/components/IconWrapper.vue';
import { notify } from '@/composables/useNotifications';
import type { CreateTarefaDto, UpdateTarefaDto } from '@/types';

const route = useRoute();
const router = useRouter();
const tarefasStore = useTarefasStore();
const projetosStore = useProjetosStore();
const { loading } = storeToRefs(tarefasStore);

const isEdit = computed(() => !!route.params.id);
const projetos = computed(() => projetosStore.projetosAtivos);

const form = ref<CreateTarefaDto>({
  titulo: '',
  descricao: '',
  status: 'Pendente',
  responsavel: '',
  dataPrazo: '',
  prioridade: 1,
  projetoId: 0,
});

const errors = ref<Record<string, string>>({});

const validateForm = (): boolean => {
  errors.value = {};

  if (!form.value.titulo || form.value.titulo.trim().length === 0) {
    errors.value.titulo = 'O título da tarefa é obrigatório';
  }

  if (!form.value.projetoId || form.value.projetoId === 0) {
    errors.value.projetoId = 'Selecione um projeto';
  }

  if (!form.value.responsavel || form.value.responsavel.trim().length === 0) {
    errors.value.responsavel = 'O responsável é obrigatório';
  }

  if (!form.value.status) {
    errors.value.status = 'O status é obrigatório';
  }

  if (form.value.dataPrazo) {
    const prazo = new Date(form.value.dataPrazo);
    const hoje = new Date();
    hoje.setHours(0, 0, 0, 0);
    if (prazo < hoje) {
      errors.value.dataPrazo = 'A data de prazo não pode ser no passado';
    }
  }

  return Object.keys(errors.value).length === 0;
};

onMounted(async () => {
  try {
    await projetosStore.fetchProjetos();
    
    if (isEdit.value) {
      const tarefa = await tarefasStore.fetchTarefa(Number(route.params.id));
      form.value = {
        titulo: tarefa.titulo,
        descricao: tarefa.descricao || '',
        status: tarefa.status,
        responsavel: tarefa.responsavel,
        dataPrazo: tarefa.dataPrazo?.split('T')[0] || '',
        prioridade: tarefa.prioridade,
        projetoId: tarefa.projetoId,
      };
    }
  } catch (err: any) {
    notify.error('Erro ao Carregar', 'Não foi possível carregar os dados.');
    router.push('/tarefas');
  }
});

const handleSubmit = async () => {
  if (!validateForm()) {
    notify.warning('Formulário Inválido', 'Por favor, corrija os erros antes de continuar.');
    return;
  }

  try {
    if (isEdit.value) {
      await tarefasStore.updateTarefa(Number(route.params.id), form.value as UpdateTarefaDto);
      notify.success('Tarefa Atualizada', 'A tarefa foi atualizada com sucesso.');
    } else {
      await tarefasStore.createTarefa(form.value);
      notify.success('Tarefa Criada', 'A tarefa foi criada com sucesso.');
    }
    router.push('/tarefas');
  } catch (err: any) {
    const errorMessage = err.response?.data?.message || err.message || 'Erro ao salvar tarefa';
    notify.error('Erro ao Salvar', errorMessage);
  }
};
</script>

