import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Job, JobDto } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class JobService {

  private apiUrl = 'http://localhost:54571/api/job';

  constructor(private http: HttpClient) {}

  getAllJobs(): Observable<Job[]> {
    return this.http.get<Job[]>(this.apiUrl);
  }

  getJobById(id: number): Observable<Job> {
    return this.http.get<Job>(`${this.apiUrl}/${id}`);
  }

  searchJobs(keyword?: string, location?: string, category?: string): Observable<Job[]> {
    let params = new HttpParams();
    if (keyword)  params = params.set('keyword',  keyword);
    if (location) params = params.set('location', location);
    if (category) params = params.set('category', category);
    return this.http.get<Job[]>(`${this.apiUrl}/search`, { params });
  }

  getAllJobsAdmin(): Observable<Job[]> {
    return this.http.get<Job[]>(`${this.apiUrl}/admin/all`);
  }

  getApplicants(jobId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${jobId}/applicants`);
  }

  addJob(dto: JobDto): Observable<any> {
    return this.http.post(this.apiUrl, dto);
  }

  updateJob(id: number, dto: JobDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, dto);
  }

  deleteJob(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
