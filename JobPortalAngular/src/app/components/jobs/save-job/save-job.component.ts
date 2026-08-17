import { Component, OnInit } from '@angular/core';
import { SavedjobService } from 'src/app/services/savedjob.service';
import { SavedJob } from 'src/app/models/models';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';

@Component({
  selector: 'app-save-job',
  templateUrl: './save-job.component.html',
  styleUrls: ['./save-job.component.css']
})
export class SaveJobComponent implements OnInit {

  savedJobs: SavedJob[] = [];
  loading = true;
  removingId: number | null = null;
  searchText = '';
  activeFilter = 'All';
  filters = ['All', 'Remote', 'Full Time', 'Part Time', 'Contract', 'Internship'];
 
  constructor(private savedjobService: SavedjobService) {}
 
  ngOnInit(): void {
    this.loadJobs();
  }
 
  loadJobs(): void {
    this.loading = true;
    this.savedjobService.getSavedJobs().subscribe({
      next: (data) => { this.savedJobs = data; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }
 
  removeJob(savedJobId: number): void {
    this.removingId = savedJobId;
    this.savedjobService.deleteSavedJob(savedJobId).subscribe({
      next: () => {
        this.savedJobs = this.savedJobs.filter(j => j.savedJobId !== savedJobId);
        this.removingId = null;
      },
      error: () => { this.removingId = null; }
    });
  }
 
  setFilter(f: string): void {
    this.activeFilter = f;
  }
 
  get filteredJobs(): SavedJob[] {
    let jobs = this.savedJobs;
    if (this.activeFilter !== 'All') {
      jobs = jobs.filter(j =>
        j.jobType?.toLowerCase() === this.activeFilter.toLowerCase()
      );
    }
    if (this.searchText.trim()) {
      const q = this.searchText.toLowerCase();
      jobs = jobs.filter(j =>
        j.jobTitle?.toLowerCase().includes(q) ||
        j.location?.toLowerCase().includes(q) ||
        j.category?.toLowerCase().includes(q) ||
        j.skills?.toLowerCase().includes(q)
      );
    }
    return jobs;
  }
 
  getSkills(skills: string): string[] {
    if (!skills) return [];
    return skills.split(',').map(s => s.trim()).filter(Boolean).slice(0, 4);
  }
 
  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('en-IN', {
      day: '2-digit', month: 'short', year: 'numeric'
    });
  }
 
  getInitial(title: string): string {
    return title ? title.charAt(0).toUpperCase() : '?';
  }

//   formatSalary(salary: string): string {
//   const num = Number(salary.replace(/[^0-9]/g, ''));
//   if (!num) return salary;
//   return '₹' + num.toLocaleString('en-IN');
// }

formatSalary(salary: string): string {
  if (!salary) return '';
  const num = Number(salary.toString().replace(/[^0-9]/g, ''));
  if (!num) return salary;
  return '₹' + num.toLocaleString('en-IN');
}

}
