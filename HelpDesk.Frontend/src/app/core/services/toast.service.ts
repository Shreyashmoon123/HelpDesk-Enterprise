import { Injectable, signal } from '@angular/core';

export interface ToastMessage {
  id: number;
  type: 'success' | 'danger' | 'warning' | 'info';
  title: string;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private nextId = 1;
  private readonly toastsSignal = signal<ToastMessage[]>([]);

  readonly toasts = this.toastsSignal.asReadonly();

  show(type: ToastMessage['type'], message: string, title?: string, durationMs = 4500): void {
    const defaultTitle: Record<ToastMessage['type'], string> = {
      success: 'Success',
      danger: 'Error',
      warning: 'Warning',
      info: 'Notification',
    };
    const toast: ToastMessage = {
      id: this.nextId++,
      type,
      title: title ?? defaultTitle[type],
      message,
    };
    this.toastsSignal.update((list) => [...list, toast]);

    if (durationMs > 0) {
      setTimeout(() => this.dismiss(toast.id), durationMs);
    }
  }

  success(message: string, title?: string): void {
    this.show('success', message, title);
  }

  error(message: string, title?: string): void {
    this.show('danger', message, title, 6000);
  }

  warning(message: string, title?: string): void {
    this.show('warning', message, title);
  }

  info(message: string, title?: string): void {
    this.show('info', message, title);
  }

  dismiss(id: number): void {
    this.toastsSignal.update((list) => list.filter((t) => t.id !== id));
  }
}
