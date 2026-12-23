import { Injectable, inject, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { NotificationResponse } from '../../shared/models/operations.models';
import { AuthService } from './auth.service';
import { NotificationService } from './notification.service';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private readonly authService = inject(AuthService);
  private readonly notificationService = inject(NotificationService);
  private readonly toastService = inject(ToastService);

  private connection: signalR.HubConnection | null = null;
  readonly connected = signal(false);

  async start(): Promise<void> {
    if (this.connection || !this.authService.isAuthenticated()) {
      return;
    }

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(environment.notificationHubUrl, {
        accessTokenFactory: () => this.authService.getAccessToken() ?? '',
      })
      .withAutomaticReconnect([2000, 5000, 10000, 30000])
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.connection.on('ReceiveNotification', (notification: NotificationResponse) => {
      this.notificationService.prependIncoming(notification);
      this.toastService.info(notification.message, notification.title);
    });

    this.connection.onreconnected(() => this.connected.set(true));
    this.connection.onclose(() => this.connected.set(false));

    try {
      await this.connection.start();
      this.connected.set(true);
    } catch {
      this.connected.set(false);
    }
  }

  async stop(): Promise<void> {
    if (!this.connection) return;
    const conn = this.connection;
    this.connection = null;
    this.connected.set(false);
    try {
      await conn.stop();
    } catch {
      // Ignore disconnect errors on logout/navigation
    }
  }
}
