import axios from 'axios';
import type {
  Projeto,
  CreateProjetoDto,
  UpdateProjetoDto,
  Tarefa,
  CreateTarefaDto,
  UpdateTarefaDto,
  UpdateTarefaStatusDto,
  TarefaFilterDto,
  DashboardMetricas,
} from '@/types';

// Determinar a URL da API baseada no ambiente
const getApiUrl = () => {
  // Se está rodando no navegador, SEMPRE usa URL relativa
  // O nginx (no Docker) ou o proxy do Vite (no dev) faz o encaminhamento
  if (typeof window !== 'undefined') {
    return ''; // URL relativa - nginx/proxy faz o redirecionamento
  }
  
  // Se VITE_API_URL está definida e não estamos no navegador (SSR - raro)
  const envUrl = import.meta.env.VITE_API_URL;
  if (envUrl && envUrl !== '') {
    return envUrl;
  }
  
  // Fallback
  return '';
};

const api = axios.create({
  baseURL: getApiUrl(),
  headers: {
    'Content-Type': 'application/json',
  },
});

// Interceptors para tratamento de erros
api.interceptors.response.use(
  (response) => response,
  (error) => {
    const message = error.response?.data?.message || error.message || 'Erro ao processar requisição';
    console.error('API Error:', message);
    return Promise.reject(error);
  }
);

export const projetosApi = {
  getAll: async (): Promise<Projeto[]> => {
    const response = await api.get<Projeto[]>('/api/projetos');
    return response.data;
  },

  getById: async (id: number): Promise<Projeto> => {
    const response = await api.get<Projeto>(`/api/projetos/${id}`);
    return response.data;
  },

  create: async (data: CreateProjetoDto): Promise<Projeto> => {
    const response = await api.post<Projeto>('/api/projetos', data);
    return response.data;
  },

  update: async (id: number, data: UpdateProjetoDto): Promise<Projeto> => {
    const response = await api.put<Projeto>(`/api/projetos/${id}`, data);
    return response.data;
  },

  delete: async (id: number): Promise<void> => {
    await api.delete(`/api/projetos/${id}`);
  },
};

export const tarefasApi = {
  getAll: async (filters?: TarefaFilterDto): Promise<Tarefa[]> => {
    const response = await api.get<Tarefa[]>('/api/tarefas', { params: filters });
    return response.data;
  },

  getById: async (id: number): Promise<Tarefa> => {
    const response = await api.get<Tarefa>(`/api/tarefas/${id}`);
    return response.data;
  },

  create: async (data: CreateTarefaDto): Promise<Tarefa> => {
    const response = await api.post<Tarefa>('/api/tarefas', data);
    return response.data;
  },

  update: async (id: number, data: UpdateTarefaDto): Promise<Tarefa> => {
    const response = await api.put<Tarefa>(`/api/tarefas/${id}`, data);
    return response.data;
  },

  updateStatus: async (id: number, data: UpdateTarefaStatusDto): Promise<Tarefa> => {
    const response = await api.patch<Tarefa>(`/api/tarefas/${id}/status`, data);
    return response.data;
  },

  delete: async (id: number): Promise<void> => {
    await api.delete(`/api/tarefas/${id}`);
  },
};

export const dashboardApi = {
  getMetricas: async (): Promise<DashboardMetricas> => {
    const response = await api.get<any>('/api/dashboard/metricas');
    // Converter de PascalCase (backend) para camelCase (frontend)
    const data = response.data;
    console.log('Resposta bruta do backend:', data);
    
    const metricas = {
      totalTarefasPorStatus: data.TotalTarefasPorStatus || data.totalTarefasPorStatus || {},
      tarefasAtrasadas: data.TarefasAtrasadas ?? data.tarefasAtrasadas ?? 0,
      tarefasConcluidasNoPrazo: data.TarefasConcluidasNoPrazo ?? data.tarefasConcluidasNoPrazo ?? 0,
      taxaConclusao: data.TaxaConclusao ?? data.taxaConclusao ?? 0,
    };
    
    console.log('Métricas convertidas:', metricas);
    return metricas;
  },
};

