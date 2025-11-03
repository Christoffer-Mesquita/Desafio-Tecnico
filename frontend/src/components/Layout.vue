<template>
  <div class="flex min-h-screen">
    <!-- Desktop Sidebar -->
    <aside class="hidden md:block w-72 bg-white/90 backdrop-blur-xl shadow-2xl fixed h-full z-20 border-r border-gray-200">
      <div class="p-6 h-full flex flex-col">
        <div class="mb-8">
          <div class="flex items-center gap-3 mb-2">
            <div class="w-10 h-10 bg-gradient-to-br from-blue-600 to-indigo-600 rounded-xl flex items-center justify-center shadow-lg">
              <span class="text-white text-xl font-bold">T</span>
            </div>
            <h1 class="text-2xl font-extrabold bg-gradient-to-r from-blue-600 to-indigo-600 bg-clip-text text-transparent">
              TaskManager
            </h1>
          </div>
          <p class="text-xs text-gray-500 ml-1">Gerenciamento de Projetos</p>
        </div>
        
        <nav class="flex-1 space-y-2">
          <router-link
            v-for="item in menuItems"
            :key="item.path"
            :to="item.path"
            class="sidebar-link"
            :class="{ active: $route.path === item.path }"
          >
            <IconWrapper :name="item.iconName" class="w-6 h-6 mr-3" />
            <span>{{ item.label }}</span>
          </router-link>
        </nav>

        <div class="mt-auto pt-6 border-t border-gray-200">
          <div class="text-xs text-gray-500 text-center">
            <p class="font-semibold text-gray-700 mb-1">Versão 1.0</p>
            <p>© 2025 TaskManager</p>
          </div>
        </div>
      </div>
    </aside>

    <!-- Main Content -->
    <main class="flex-1 ml-0 md:ml-72 min-h-screen">
      <div class="p-4 md:p-8 max-w-7xl mx-auto">
        <slot />
      </div>
    </main>

    <!-- Mobile Menu Toggle -->
    <button
      @click="mobileMenuOpen = !mobileMenuOpen"
      class="md:hidden fixed bottom-4 right-4 z-30 w-14 h-14 bg-gradient-to-r from-blue-600 to-indigo-600 text-white rounded-full shadow-2xl flex items-center justify-center hover:scale-110 transition-transform"
    >
      <IconWrapper :name="mobileMenuOpen ? 'close' : 'menu'" class="w-6 h-6 text-white" />
    </button>

    <!-- Mobile Sidebar Overlay -->
    <div
      v-if="mobileMenuOpen"
      class="md:hidden fixed inset-0 bg-black bg-opacity-50 z-10"
      @click="mobileMenuOpen = false"
    ></div>

    <!-- Mobile Sidebar -->
    <aside
      :class="{ 'translate-x-0': mobileMenuOpen, '-translate-x-full': !mobileMenuOpen }"
      class="md:hidden fixed left-0 top-0 h-full w-72 bg-white/95 backdrop-blur-xl shadow-2xl z-20 transition-transform duration-300"
    >
      <div class="p-6 h-full flex flex-col">
        <div class="mb-8">
          <div class="flex items-center gap-3 mb-2">
            <div class="w-10 h-10 bg-gradient-to-br from-blue-600 to-indigo-600 rounded-xl flex items-center justify-center shadow-lg">
              <span class="text-white text-xl font-bold">T</span>
            </div>
            <h1 class="text-2xl font-extrabold bg-gradient-to-r from-blue-600 to-indigo-600 bg-clip-text text-transparent">
              TaskManager
            </h1>
          </div>
          <p class="text-xs text-gray-500 ml-1">Gerenciamento de Projetos</p>
        </div>
        
        <nav class="flex-1 space-y-2">
          <router-link
            v-for="item in menuItems"
            :key="item.path"
            :to="item.path"
            class="sidebar-link"
            :class="{ active: $route.path === item.path }"
            @click="mobileMenuOpen = false"
          >
            <IconWrapper :name="item.iconName" class="w-6 h-6 mr-3" />
            <span>{{ item.label }}</span>
          </router-link>
        </nav>
      </div>
    </aside>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import IconWrapper from './IconWrapper.vue';

const menuItems = [
  { path: '/', label: 'Dashboard', iconName: 'dashboard' },
  { path: '/projetos', label: 'Projetos', iconName: 'projetos' },
  { path: '/tarefas', label: 'Tarefas', iconName: 'tarefas' },
];

const mobileMenuOpen = ref(false);
</script>

