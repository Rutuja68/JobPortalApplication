import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SavedJob } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class SavedjobService {

   private base = 'http://localhost:54571/api/savedjobs';
 
  constructor(private http: HttpClient) {}
 
  saveJob(jobId: number): Observable<any> {
    return this.http.post(`${this.base}/save`, { jobId });
  }
 
  getSavedJobs(): Observable<SavedJob[]> {
    return this.http.get<SavedJob[]>(`${this.base}/user`);
  }
 
  isJobSaved(jobId: number): Observable<{ isSaved: boolean }> {
    return this.http.get<{ isSaved: boolean }>(`${this.base}/check/${jobId}`);
  }
 
  deleteSavedJob(savedJobId: number): Observable<any> {
    return this.http.delete(`${this.base}/${savedJobId}`);
  }
}

