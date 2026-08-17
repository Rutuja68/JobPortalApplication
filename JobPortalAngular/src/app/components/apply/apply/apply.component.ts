import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { JobService } from 'src/app/services/job.service';
import { ApplicationService } from 'src/app/services/application.service';
import { AuthService } from 'src/app/services/auth.service';
import { Job } from 'src/app/models/models';
import { NavbarComponent } from '../../shared/navbar/navbar.component';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-apply',
  templateUrl: './apply.component.html',
  styleUrls: ['./apply.component.css']
})
export class ApplyComponent implements OnInit {

  job: Job | null = null;
  resumeFile: File | null = null;
  coverLetter = '';
  loading = false; errorMsg = ''; successMsg = '';
  jobId = 0;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private jobService: JobService,
    private appService: ApplicationService,
    public auth: AuthService
  ) {}

  ngOnInit() {
    this.jobId = Number(this.route.snapshot.paramMap.get('id'));
    this.jobService.getJobById(this.jobId).subscribe(j => this.job = j);
  }

  onFileSelect(event: any) {
    this.resumeFile = event.target.files[0] || null;
  }

  onSubmit() {
    if (!this.resumeFile) return;
    this.loading = true; this.errorMsg = '';
    this.appService.uploadResume(this.resumeFile).subscribe({
      next: res => {
        this.appService.applyJob(this.jobId, res.resumePath, this.coverLetter).subscribe({
          next: () => {
            this.loading = false;
            this.successMsg = '🎉 Application submitted successfully!';
            setTimeout(() => this.router.navigate(['/my-applications']), 1800);
          },
          error: err => {
            this.loading = false;
            this.errorMsg = err.error?.message || 'Application failed. You may have already applied.';
          }
        });
      },
      error: () => { this.loading = false; this.errorMsg = 'Resume upload failed.'; }
    });
  }

}
