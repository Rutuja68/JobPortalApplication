import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { JobService } from 'src/app/services/job.service';
import { AuthService } from 'src/app/services/auth.service';
import { Job } from 'src/app/models/models';
import { NavbarComponent } from '../../shared/navbar/navbar.component';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';


@Component({
  selector: 'app-job-list',
  templateUrl: './job-list.component.html',
  styleUrls: ['./job-list.component.css']
})
export class JobListComponent implements OnInit {

  allJobs: Job[] = [];
  jobs: Job[] = [];
  loading = true;
  keyword = ''; location = ''; category = '';
  selectedType = 'All';
  categories = ['IT', 'Finance', 'Marketing', 'Design', 'Management', 'Sales'];
  jobTypes = ['All', 'Full-Time', 'Part-Time', 'Internship', 'Contract'];

  constructor(public auth: AuthService, private jobService: JobService) {}

  ngOnInit() {
    this.jobService.getAllJobs().subscribe({
      next: jobs => { this.allJobs = jobs; this.jobs = jobs; this.loading = false; },
      error: () => this.loading = false
    });
  }

  onSearch() {
    const kw = this.keyword.toLowerCase();
    const loc = this.location.toLowerCase();
    const cat = this.category.toLowerCase();
    this.jobs = this.allJobs.filter(j =>
      (!kw  || j.title.toLowerCase().includes(kw) || (j.skills || '').toLowerCase().includes(kw)) &&
      (!loc || j.location.toLowerCase().includes(loc)) &&
      (!cat || j.category.toLowerCase().includes(cat)) &&
      (this.selectedType === 'All' || j.jobType === this.selectedType)
    );
  }

  filterByType(type: string) {
    this.selectedType = type;
    this.onSearch();
  }

  clearFilters() {
    this.keyword = ''; this.location = ''; this.category = ''; this.selectedType = 'All';
    this.jobs = this.allJobs;
  }

}
