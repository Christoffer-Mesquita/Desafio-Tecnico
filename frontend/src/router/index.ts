import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'Dashboard',
    component: () => import('@/views/DashboardView.vue'),
  },
  {
    path: '/projetos',
    name: 'Projetos',
    component: () => import('@/views/ProjetosView.vue'),
  },
  {
    path: '/projetos/novo',
    name: 'NovoProjeto',
    component: () => import('@/views/ProjetoFormView.vue'),
  },
  {
    path: '/projetos/:id/editar',
    name: 'EditarProjeto',
    component: () => import('@/views/ProjetoFormView.vue'),
    props: true,
  },
  {
    path: '/tarefas',
    name: 'Tarefas',
    component: () => import('@/views/TarefasView.vue'),
  },
  {
    path: '/tarefas/nova',
    name: 'NovaTarefa',
    component: () => import('@/views/TarefaFormView.vue'),
  },
  {
    path: '/tarefas/:id/editar',
    name: 'EditarTarefa',
    component: () => import('@/views/TarefaFormView.vue'),
    props: true,
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;

