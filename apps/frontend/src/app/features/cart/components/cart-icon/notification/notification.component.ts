import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NotificationService, Notification } from '../../services/notification.service';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-notification',
  template: `
    <sl-alert *ngFor="let notification of notifications" [variant]="notification.variant" open>
      {{ notification.message }}
    </sl-alert>
  `,
  styleUrls: ['./notification.component.scss'],
  standalone: true,
  imports: [CommonModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class NotificationComponent {
  notifications: Notification[] = [];
  notificationService = inject(NotificationService);

  constructor() {
    this.notificationService.notifications.subscribe(notification => {
      this.notifications.push(notification);
      setTimeout(() => {
        this.notifications = this.notifications.filter(n => n !== notification);
      }, 3000);
    });
  }
}