import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { JobService } from 'src/app/services/job.service';
import { ApplicationService } from 'src/app/services/application.service';
import { AuthService } from 'src/app/services/auth.service';
import { Job } from 'src/app/models/models';

@Component({
  selector: 'app-admin-dashboard',
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.css']
})
export class AdminDashboardComponent implements OnInit {

  jobs: Job[] = [];
  stats = { totalJobs: 0, totalUsers: 0, totalApplications: 0, totalHired: 0 };
  loading = true;
  deletingId: number | null = null;

  constructor(
    public auth: AuthService,
    private jobService: JobService,
    private appService: ApplicationService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadJobs();
    this.loadStats();
  }

  loadJobs(): void {
    this.loading = true;
    this.jobService.getAllJobsAdmin().subscribe({
      next: (j) => {
        // ✅ Only show active jobs in dashboard
        this.jobs = j.filter((job: any) => job.isActive);
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  loadStats(): void {
    this.appService.getAdminStats().subscribe({
      next: (s) => { this.stats = s; },
      error: () => {}
    });
  }

  deleteJob(job: Job): void {
    if (!confirm(`Delete "${job.title}"?`)) return;

    this.deletingId = job.jobId;
    this.jobService.deleteJob(job.jobId).subscribe({
      next: () => {
        // ✅ Remove from local list immediately
        this.jobs = this.jobs.filter(j => j.jobId !== job.jobId);
        this.deletingId = null;
        // ✅ Reload stats so Active Jobs count updates
        this.loadStats();
      },
      error: (err) => {
        this.deletingId = null;
        alert('Delete failed: ' + (err.error?.message || 'Unknown error'));
      }
    });
  }
}