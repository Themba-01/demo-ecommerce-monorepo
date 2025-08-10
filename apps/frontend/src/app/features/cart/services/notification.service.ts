import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

export interface Notification {
  message: string;
  variant: 'success' | 'danger';
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  notifications = new Subject<Notification>();

  success(message: string) {
    this.notifications.next({ message, variant: 'success' });
  }

  error(message: string) {
    this.notifications.next({ message, variant: 'danger' });
  }
}