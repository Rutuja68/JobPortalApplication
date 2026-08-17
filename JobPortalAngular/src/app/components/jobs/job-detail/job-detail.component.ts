import { Component, OnInit } from '@angular/core';
import { Component as C2, OnInit as OI } from '@angular/core';
import { CommonModule as CM2 } from '@angular/common';
import { ActivatedRoute as AR, RouterLink as RL2 } from '@angular/router';
import { JobService as JS2 } from 'src/app/services/job.service';
import { AuthService as AS2 } from 'src/app/services/auth.service';
import { Job as J2 } from 'src/app/models/models';
import { NavbarComponent as NC } from '../../shared/navbar/navbar.component';
import { SavedjobService } from 'src/app/services/savedjob.service';
import { RecruiterService } from 'src/app/services/recruiter.service';
import { RecruiterProfile } from 'src/app/models/models';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';


@Component({
  selector: 'app-job-detail',
  templateUrl: './job-detail.component.html',
  styleUrls: ['./job-detail.component.css']
})
export class JobDetailComponent implements OnInit {

  job: J2 | null = null; 
  loading = true;
  apiBase = 'http://localhost:54571';
  // ✅ Save Job properties
  isSaved = false;
  saveLoading = false;

  // ✅ Recruiter
  recruiter: RecruiterProfile | null = null;

  constructor(public auth: AS2, private route: AR, private jobService: JS2,
    private savedJobService: SavedjobService,
  private recruiterService: RecruiterService) {}


  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.jobService.getJobById(id).subscribe({
      next: (j) => {
        this.job = j;
        this.loading = false;
        
        if (this.auth.isUser) {
          this.checkIfSaved(j.jobId);
        }
      },
      error: () => { this.loading = false; }
    });

    // ✅ Load recruiter profile
    this.recruiterService.getProfile().subscribe({
      next: (res) => {
        if (res.exists && res.profile) this.recruiter = res.profile;
      }
    });
  }
  // ✅ Check if this job is already saved
  checkIfSaved(jobId: number): void {
    this.savedJobService.isJobSaved(jobId).subscribe({
      next: (res) => { this.isSaved = res.isSaved; },
      error: () => { this.isSaved = false; }
    });
  }

  // ✅ Toggle save / unsave
  toggleSave(): void {
    if (!this.job) return;

    if (this.isSaved) {
      // Unsave — need savedJobId from list
      this.saveLoading = true;
      this.savedJobService.getSavedJobs().subscribe({
        next: (jobs) => {
          const match = jobs.find(j => j.jobId === this.job!.jobId);
          if (match) {
            this.savedJobService.deleteSavedJob(match.savedJobId).subscribe({
              next: () => {
                this.isSaved = false;
                this.saveLoading = false;
              },
              error: () => { this.saveLoading = false; }
            });
          } else {
            this.saveLoading = false;
          }
        },
        error: () => { this.saveLoading = false; }
      });
    } else {
      // Save this job
      this.saveLoading = true;
      this.savedJobService.saveJob(this.job.jobId).subscribe({
        next: () => {
          this.isSaved = true;
          this.saveLoading = false;
        },
        error: () => { this.saveLoading = false; }
      });
    }
  }

}
