import { Component } from '@angular/core';
import { Component as C5, OnInit as OI5 } from '@angular/core';
import { CommonModule as CM5 } from '@angular/common';
import { ActivatedRoute as AR5, RouterLink as RL5 } from '@angular/router';
import { JobService as JS5 } from 'src/app/services/job.service';
import { ApplicationService as AppSvc5 } from 'src/app/services/application.service';
import { NavbarComponent as NC5 } from '../../shared/navbar/navbar.component';

@Component({
  selector: 'app-applicants',
  templateUrl: './applicants.component.html',
  styleUrls: ['./applicants.component.css']
})
export class ApplicantsComponent implements OI5 {

  applicants: any[] = []; loading = true; jobId = 0;
  constructor(private route: AR5, private jobService: JS5, private appSvc: AppSvc5) {}
  ngOnInit() {
    this.jobId = Number(this.route.snapshot.paramMap.get('id'));
    this.jobService.getApplicants(this.jobId).subscribe({ next: a => { this.applicants = a; this.loading = false; }, error: () => this.loading = false });
  }
  statusClass(s: string) {
    const m: any = {'Applied':'status-applied','Under Review':'status-under-review','Shortlisted':'status-shortlisted','Rejected':'status-rejected','Hired':'status-hired'};
    return m[s] || 'status-applied';
  }
  updateStatus(applicant: any, event: any) {
    const newStatus = event.target.value;
    this.appSvc.updateStatus(applicant.applicationId, newStatus).subscribe({
      next: () => applicant.status = newStatus,
      error: () => alert('Failed to update status')
    });
  }

}
