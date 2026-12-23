import { Component, ElementRef, HostListener, inject, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';
import { SignalRService } from '../../core/services/signalr.service';
import { RelativeTimePipe } from '../../shared/pipes/relative-time.pipe';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [FormsModule, RouterLink, RelativeTimePipe],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
})
export class Header {
  private readonly elementRef = inject(ElementRef);
  private readonly router = inject(Router);
  protected readonly authService = inject(AuthService);
  protected readonly notificationService = inject(NotificationService);
  protected readonly signalR = inject(SignalRService);

  readonly toggleCollapse = output<void>();
  readonly toggleMobile = output<void>();

  protected searchTerm = '';
  protected readonly showNotifications = signal(false);
  protected readonly showProfile = signal(false);

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.showNotifications.set(false);
      this.showProfile.set(false);
    }
  }

  protected onSearch(): void {
    const q = this.searchTerm.trim();
    this.router.navigate(['/tickets'], {
      queryParams: q ? { search: q } : undefined,
    });
  }

  protected toggleNotifications(): void {
    const next = !this.showNotifications();
    this.showNotifications.set(next);
    this.showProfile.set(false);
    if (next) {
      this.notificationService.load();
    }
  }

  protected toggleProfile(): void {
    this.showProfile.update((v) => !v);
    this.showNotifications.set(false);
  }

  protected markRead(id: string, alreadyRead: boolean): void {
    if (alreadyRead) return;
    this.notificationService.markAsRead(id).subscribe();
  }

  protected markAllRead(): void {
    this.notificationService.markAllAsRead().subscribe();
  }

  protected logout(): void {
    this.showProfile.set(false);
    this.signalR.stop();
    this.notificationService.clear();
    this.authService.logout(true);
  }
}
