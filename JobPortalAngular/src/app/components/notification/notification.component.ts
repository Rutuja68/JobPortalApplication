import { Component, OnInit, HostListener } from '@angular/core';
import { NotificationService } from 'src/app/services/notification.service';
import { Notification  } from 'src/app/models/models';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';


@Component({
  selector: 'app-notification',
  templateUrl: './notification.component.html',
  styleUrls: ['./notification.component.css']
})
export class NotificationComponent implements OnInit {

 // notification.component.ts
  notifications: Notification[] = [];
  unreadCount = 0;
  loading = false;
  isOpen = false;

  constructor(private notifService: NotificationService) {}

  ngOnInit(): void {
    this.loadUnreadCount();
  }

  togglePanel(): void {
    this.isOpen = !this.isOpen;
    if (this.isOpen) this.loadNotifications();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.notif-wrapper')) {
      this.isOpen = false;
    }
  }

  loadNotifications(): void {
    this.loading = true;
    this.notifService.getAll().subscribe({
      next: (data) => { this.notifications = data; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  loadUnreadCount(): void {
    this.notifService.getUnreadCount().subscribe({
      next: (res) => { this.unreadCount = res.count; }
    });
  }

  markRead(id: number): void {
    const n = this.notifications.find(x => x.notifId === id);
    if (!n || n.isRead) return;
    this.notifService.markRead(id).subscribe(() => {
      n.isRead = true;
      this.unreadCount = Math.max(0, this.unreadCount - 1);
    });
  }

  markAllRead(): void {
    this.notifService.markAllRead().subscribe(() => {
      this.notifications.forEach(n => n.isRead = true);
      this.unreadCount = 0;
    });
  }

  clearAll(): void {
    this.notifService.clearAll().subscribe(() => {
      this.notifications = [];
      this.unreadCount = 0;
    });
  }

  getTypeIcon(type: string): string {
    const map: { [k: string]: string } = {
      application: '📋', job: '💼', message: '✉️', alert: '🔔'
    };
    return map[type?.toLowerCase()] ?? '🔔';
  }

  timeAgo(dateStr: string): string {
    const diff = (Date.now() - new Date(dateStr).getTime()) / 1000;
    if (diff < 60) return 'just now';
    if (diff < 3600) return `${Math.floor(diff / 60)}m ago`;
    if (diff < 86400) return `${Math.floor(diff / 3600)}h ago`;
    return `${Math.floor(diff / 86400)}d ago`;
  }
}


