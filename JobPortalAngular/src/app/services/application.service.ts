import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Application } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private apiUrl = 'http://localhost:54571/api/application';

  constructor(private http: HttpClient) {}

  uploadResume(file: File): Observable<{ resumePath: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ resumePath: string }>(`${this.apiUrl}/upload-resume`, formData);
  }

  applyJob(jobId: number, resumePath: string, coverLetter?: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/apply`, { jobId, resumePath, coverLetter });
  }

  getUserApplications(userId: number): Observable<Application[]> {
    return this.http.get<Application[]>(`${this.apiUrl}/user/${userId}`);
  }

  updateStatus(applicationId: number, status: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/status/${applicationId}`, { status });
  }

  // getAdminStats(): Observable<any> {
  //   return this.http.get(`http://localhost:54571/api/application`);
  // }

  // ✅ Fix — use correct endpoint
getAdminStats(): Observable<any> {
  return this.http.get(`http://localhost:54571/api/job/stats`);
}
}
