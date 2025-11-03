import { ref } from 'vue';

export interface ConfirmOptions {
  title: string;
  message?: string;
  details?: string;
  confirmText?: string;
  cancelText?: string;
  type?: 'danger' | 'warning' | 'info';
}

const isOpen = ref(false);
const loading = ref(false);
const options = ref<ConfirmOptions>({
  title: 'Confirmar',
  message: '',
  confirmText: 'Confirmar',
  cancelText: 'Cancelar',
  type: 'danger',
});

let resolvePromise: ((value: boolean) => void) | null = null;

export const useConfirm = () => {
  const confirm = (opts: ConfirmOptions): Promise<boolean> => {
    options.value = {
      title: opts.title,
      message: opts.message || '',
      details: opts.details || '',
      confirmText: opts.confirmText || 'Confirmar',
      cancelText: opts.cancelText || 'Cancelar',
      type: opts.type || 'danger',
    };
    isOpen.value = true;
    loading.value = false;

    return new Promise<boolean>((resolve) => {
      resolvePromise = resolve;
    });
  };

  const setLoading = (value: boolean) => {
    loading.value = value;
  };

  const handleConfirm = () => {
    if (loading.value) return;
    isOpen.value = false;
    loading.value = false;
    if (resolvePromise) {
      resolvePromise(true);
      resolvePromise = null;
    }
  };

  const handleCancel = () => {
    if (loading.value) return;
    isOpen.value = false;
    loading.value = false;
    if (resolvePromise) {
      resolvePromise(false);
      resolvePromise = null;
    }
  };

  return {
    isOpen,
    loading,
    options,
    confirm,
    setLoading,
    handleConfirm,
    handleCancel,
  };
};

