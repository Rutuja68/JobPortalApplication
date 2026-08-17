import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { RecruiterProfile, RecruiterResponse,  } from '../models/models'; 

@Injectable({
  providedIn: 'root'
})
export class RecruiterService {

  private base = 'http://localhost:54571/api/recruiter';
 
  constructor(private http: HttpClient) {}
 
  getProfile(): Observable<RecruiterResponse> {
    return this.http.get<RecruiterResponse>(`${this.base}`);
  }
 
  saveProfile(dto: Partial<RecruiterProfile>): Observable<any> {
    return this.http.post(`${this.base}`, dto);
  }
 
  uploadLogo(file: File): Observable<{ logoUrl: string }> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<{ logoUrl: string }>(`${this.base}/upload-logo`, form);
  }
}
