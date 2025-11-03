export interface Projeto {
  id: number;
  nome: string;
  descricao?: string;
  dataCriacao: string;
  dataInicio: string;
  dataFim?: string;
  status: string;
  responsavel?: string;
  totalTarefas: number;
  tarefasConcluidas: number;
}

export interface CreateProjetoDto {
  nome: string;
  descricao?: string;
  dataInicio: string;
  dataFim?: string;
  status: string;
  responsavel?: string;
}

export interface UpdateProjetoDto {
  nome: string;
  descricao?: string;
  dataInicio: string;
  dataFim?: string;
  status: string;
  responsavel?: string;
}

export interface Tarefa {
  id: number;
  titulo: string;
  descricao?: string;
  status: string;
  responsavel: string;
  dataCriacao: string;
  dataPrazo?: string;
  dataConclusao?: string;
  prioridade: number;
  projetoId: number;
  projetoNome?: string;
  estaVencida: boolean;
}

export interface CreateTarefaDto {
  titulo: string;
  descricao?: string;
  status: string;
  responsavel: string;
  dataPrazo?: string;
  prioridade: number;
  projetoId: number;
}

export interface UpdateTarefaDto {
  titulo: string;
  descricao?: string;
  status: string;
  responsavel: string;
  dataPrazo?: string;
  prioridade: number;
  projetoId: number;
}

export interface UpdateTarefaStatusDto {
  status: string;
}

export interface TarefaFilterDto {
  projetoId?: number;
  status?: string;
  responsavel?: string;
  dataPrazoInicio?: string;
  dataPrazoFim?: string;
}

export interface DashboardMetricas {
  totalTarefasPorStatus: Record<string, number>;
  tarefasAtrasadas: number;
  tarefasConcluidasNoPrazo: number;
  taxaConclusao: number;
}

export type StatusTarefa = 'Pendente' | 'EmAndamento' | 'Concluida' | 'Cancelada';
export type PrioridadeTarefa = 1 | 2 | 3 | 4;

