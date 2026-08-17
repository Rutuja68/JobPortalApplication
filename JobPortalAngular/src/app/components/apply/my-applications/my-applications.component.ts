import { Component as C3, OnInit as OI3 } from '@angular/core';
import { CommonModule as CM3 } from '@angular/common';
import { RouterLink as RL3 } from '@angular/router';
import { ApplicationService as AppSvc } from 'src/app/services/application.service';
import { AuthService as AS3 } from 'src/app/services/auth.service';
import { Application } from 'src/app/models/models';
import { NavbarComponent as NC3 } from '../../shared/navbar/navbar.component';
import { Component } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';


@Component({
  selector: 'app-my-applications',
  templateUrl: './my-applications.component.html',
  styleUrls: ['./my-applications.component.css']
})
export class MyApplicationsComponent implements OI3 {

 applications: Application[] = []; loading = true;
 displayedColumns = ['index', 'jobTitle', 'location', 'appliedDate', 'status', 'action'];
  constructor(private appSvc: AppSvc, public auth: AS3) {}
  ngOnInit() {
    const uid = this.auth.currentUser!.userId;
    this.appSvc.getUserApplications(uid).subscribe({ next: a => { this.applications = a; this.loading = false; }, error: () => this.loading = false });
  }
  countByStatus(s: string) { return this.applications.filter(a => a.status === s).length; }
  statusClass(s: string) {
    const m: any = { 'Applied':'status-applied','Under Review':'status-under-review','Shortlisted':'status-shortlisted','Rejected':'status-rejected','Hired':'status-hired' };
    return m[s] || 'status-applied';
  }
}
