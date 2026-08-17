import { Component, OnInit, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { JobService } from 'src/app/services/job.service';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';


@Component({
  selector: 'app-resume-matcher',
  templateUrl: './resume-matcher.component.html',
  styleUrls: ['./resume-matcher.component.css']
})
export class ResumeMatcherComponent implements OnInit {

 private apiUrl = 'http://localhost:54571/api/matcher';
 
  jobId   = 0;
  job:    any = null;
  result: any = null;
 
  loading   = false;
  errorMsg  = '';
  activeTab = 'file';   // 'file' | 'text'
 
  // File upload mode
  resumeFile: File | null = null;
  uploadedPath = '';
 
  // Text mode
  resumeText = '';
 
  constructor(
    private route:      ActivatedRoute,
    private http:       HttpClient,
    private jobService: JobService
  ) {}
 
  ngOnInit() {
    this.jobId = Number(this.route.snapshot.paramMap.get('id'));
    this.jobService.getJobById(this.jobId).subscribe(j => this.job = j);
  }
 
  // ── File select ────────────────────────────────────────
  onFileSelect(event: any) {
    this.resumeFile  = event.target.files[0] || null;
    this.uploadedPath = '';
    this.result       = null;
  }
 
  // ── Analyze via uploaded file ──────────────────────────
  analyzeFile() {
    if (!this.resumeFile) { this.errorMsg = 'Please select a resume file.'; return; }
    this.loading = true; this.errorMsg = ''; this.result = null;
 
    const formData = new FormData();
    formData.append('file', this.resumeFile);
 
    // Step 1: Upload file
    this.http.post<{ resumePath: string }>(
      'http://localhost:54571/api/application/upload-resume', formData
    ).subscribe({
      next: res => {
        // Step 2: Analyze
        this.http.post<any>(`${this.apiUrl}/analyze`, {
          jobId:      this.jobId,
          resumePath: res.resumePath
        }).subscribe({
          next:  r => { this.result = r; this.loading = false; },
          error: () => { this.errorMsg = 'Analysis failed.'; this.loading = false; }
        });
      },
      error: () => { this.errorMsg = 'File upload failed.'; this.loading = false; }
    });
  }
 
  // ── Analyze via pasted text ────────────────────────────
  analyzeText() {
    if (!this.resumeText.trim()) { this.errorMsg = 'Please paste your resume text.'; return; }
    this.loading = true; this.errorMsg = ''; this.result = null;
 
    this.http.post<any>(`${this.apiUrl}/analyze-text`, {
      jobId:      this.jobId,
      resumeText: this.resumeText
    }).subscribe({
      next:  r => { this.result = r; this.loading = false; },
      error: () => { this.errorMsg = 'Analysis failed.'; this.loading = false; }
    });
  }
 
  // ── Helpers ────────────────────────────────────────────
  getCircleOffset(percent: number): number {
    const circumference = 2 * Math.PI * 54;
    return circumference - (percent / 100) * circumference;
  }
 
  getBarWidth(score: number): string { return Math.min(score, 100) + '%'; }
 
  getBarColor(score: number): string {
    if (score >= 80) return '#51cf66';
    if (score >= 60) return '#4f8ef7';
    if (score >= 40) return '#ffd43b';
    return '#ff6b6b';
  }
 
  reset() { this.result = null; this.resumeFile = null; this.resumeText = ''; this.errorMsg = ''; }

}
