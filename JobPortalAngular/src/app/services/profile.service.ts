import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  UserProfile, BasicInfoDto,
  EducationDto, ExperienceDto, ProjectDto
} from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
private base = 'http://localhost:54571/api/profile';
 
  constructor(private http: HttpClient) {}
 
  // ── Profile ─────────────────────────────────────────────
  getMyProfile(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${this.base}/me`);
  }
 
  getProfileById(userId: number): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${this.base}/${userId}`);
  }
 
  updateBasic(dto: BasicInfoDto): Observable<any> {
    return this.http.put(`${this.base}/basic`, dto);
  }
 
  uploadPhoto(file: File): Observable<{ photoUrl: string }> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<{ photoUrl: string }>(
      `${this.base}/upload-photo`, form
    );
  }
 
  uploadResume(file: File): Observable<{ resumeUrl: string }> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<{ resumeUrl: string }>(
      `${this.base}/upload-resume`, form
    );
  }
 
  // ── Education ────────────────────────────────────────────
  addEducation(dto: EducationDto): Observable<any> {
    return this.http.post(`${this.base}/education`, dto);
  }
 
  updateEducation(id: number, dto: EducationDto): Observable<any> {
    return this.http.put(`${this.base}/education/${id}`, dto);
  }
 
  deleteEducation(id: number): Observable<any> {
    return this.http.delete(`${this.base}/education/${id}`);
  }
 
  // ── Experience ───────────────────────────────────────────
  addExperience(dto: ExperienceDto): Observable<any> {
    return this.http.post(`${this.base}/experience`, dto);
  }
 
  updateExperience(id: number, dto: ExperienceDto): Observable<any> {
    return this.http.put(`${this.base}/experience/${id}`, dto);
  }
 
  deleteExperience(id: number): Observable<any> {
    return this.http.delete(`${this.base}/experience/${id}`);
  }
 
  // ── Projects ─────────────────────────────────────────────
  addProject(dto: ProjectDto): Observable<any> {
    return this.http.post(`${this.base}/project`, dto);
  }
 
  updateProject(id: number, dto: ProjectDto): Observable<any> {
    return this.http.put(`${this.base}/project/${id}`, dto);
  }
 
  deleteProject(id: number): Observable<any> {
    return this.http.delete(`${this.base}/project/${id}`);
  }

  
}
