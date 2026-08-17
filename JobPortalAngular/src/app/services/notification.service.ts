import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Notification } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {

  private base = 'http://localhost:54571//api/notification';
 
  constructor(private http: HttpClient) {}
 
  getAll(): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${this.base}`);
  }
 
  getUnreadCount(): Observable<{ count: number }> {
    return this.http.get<{ count: number }>(`${this.base}/unread-count`);
  }
 
  markRead(id: number): Observable<any> {
    return this.http.post(`${this.base}/mark-read/${id}`, {});
  }
 
  markAllRead(): Observable<any> {
    return this.http.post(`${this.base}/mark-all-read`, {});
  }
 
  clearAll(): Observable<any> {
    return this.http.delete(`${this.base}/clear`);
  }
}
