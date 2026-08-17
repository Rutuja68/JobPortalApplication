import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { JobService } from 'src/app/services/job.service';

@Component({
  selector: 'app-post-job',
  templateUrl: './post-job.component.html',
  styleUrls: ['./post-job.component.css']
})
export class PostJobComponent implements OnInit {

  form = {
    title:       '',
    description: '',
    location:    '',
    salary:      undefined as number | undefined,
    category:    '',
    jobType:     'Full-Time',
    experience:  '',
    skills:      '',
    deadline:    ''
  };

  categories = ['IT', 'Finance', 'Marketing', 'Design', 'Management', 'Sales', 'HR', 'Operations'];
  isEdit     = false;
  editId     = 0;
  loading    = false;
  errorMsg   = '';
  successMsg = '';

  constructor(
    private route:      ActivatedRoute,
    private router:     Router,
    private jobService: JobService
  ) {}

  ngOnInit() {
    this.editId = Number(this.route.snapshot.paramMap.get('id'));
    if (this.editId) {
      this.isEdit = true;
      this.jobService.getJobById(this.editId).subscribe(j => {
        this.form = {
          title:       j.title,
          description: j.description,
          location:    j.location,
          salary:      j.salary,
          category:    j.category,
          jobType:     j.jobType,
          experience:  j.experience || '',
          skills:      j.skills     || '',
          deadline:    j.deadline   || ''
        };
      });
    }
  }

  onSubmit() {
    this.loading  = true;
    this.errorMsg = '';

    const obs = this.isEdit
      ? this.jobService.updateJob(this.editId, this.form)
      : this.jobService.addJob(this.form);

    obs.subscribe({
      next: () => {
        this.loading    = false;
        this.successMsg = this.isEdit
          ? 'Job updated!'
          : 'Job posted successfully!';
        setTimeout(() => this.router.navigate(['/admin/dashboard']), 1500);
      },
      error: err => {
        this.loading  = false;
        this.errorMsg = 'Failed to save job. Please try again.';
        console.error('Job save error:', err);
      }
    });
  }
}