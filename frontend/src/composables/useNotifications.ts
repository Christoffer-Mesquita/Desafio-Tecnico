import { ref } from 'vue';

export interface Notification {
  id: number;
  type: 'success' | 'error' | 'warning' | 'info';
  title: string;
  message: string;
}

// Estado global compartilhado
const notifications = ref<Notification[]>([]);
let idCounter = 0;

export const useNotifications = () => {
  const removeNotification = (id: number) => {
    const index = notifications.value.findIndex((n) => n.id === id);
    if (index > -1) {
      notifications.value.splice(index, 1);
    }
  };

  const showNotification = (
    type: Notification['type'],
    title: string,
    message: string
  ) => {
    const notification: Notification = {
      id: idCounter++,
      type,
      title,
      message,
    };
    notifications.value.push(notification);
    setTimeout(() => {
      removeNotification(notification.id);
    }, 5000);
  };

  return {
    notifications,
    showNotification,
    removeNotification,
  };
};

// Exportar função globalmente para uso direto
let notificationInstance: ReturnType<typeof useNotifications> | null = null;

export const getNotificationInstance = () => {
  if (!notificationInstance) {
    notificationInstance = useNotifications();
  }
  return notificationInstance;
};

// Função helper para uso direto sem precisar chamar useNotifications()
export const notify = {
  success: (title: string, message: string) => {
    const instance = getNotificationInstance();
    instance.showNotification('success', title, message);
  },
  error: (title: string, message: string) => {
    const instance = getNotificationInstance();
    instance.showNotification('error', title, message);
  },
  warning: (title: string, message: string) => {
    const instance = getNotificationInstance();
    instance.showNotification('warning', title, message);
  },
  info: (title: string, message: string) => {
    const instance = getNotificationInstance();
    instance.showNotification('info', title, message);
  },
};

