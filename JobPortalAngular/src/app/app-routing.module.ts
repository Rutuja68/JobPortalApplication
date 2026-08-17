import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './components/auth/login/login.component';
import { RegisterComponent } from './components/auth/register/register.component';
import { PostJobComponent } from './components/admin/post-job/post-job.component';
import { ApplicantsComponent } from './components/admin/applicants/applicants.component';
import { JobListComponent } from './components/jobs/job-list/job-list.component';
import { ApplyComponent } from './components/apply/apply/apply.component';
import { AdminDashboardComponent } from './components/admin/admin-dashboard/admin-dashboard.component';
import { AuthGuard, UserGuard } from './guards/auth.guard';
import { JobDetailComponent } from './components/jobs/job-detail/job-detail.component';
import { MyApplicationsComponent } from './components/apply/my-applications/my-applications.component';
import { SaveJobComponent } from './components/jobs/save-job/save-job.component';
import { ProfileComponent } from './components/profile/profile.component';
import { ResumeMatcherComponent } from './components/resume-matcher/resume-matcher.component';
import { AdminRecruiterComponent } from './components/admin/admin-recruiter/admin-recruiter.component';
const routes: Routes = [
   { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  { path: 'jobs', component: JobListComponent },
  { path: 'jobs/:id', component: JobDetailComponent },

  { path: 'apply/:id', component: ApplyComponent, canActivate: [AuthGuard] },
  { path: 'my-applications', component: MyApplicationsComponent, canActivate: [AuthGuard] },

  { path: 'saved-jobs', component: SaveJobComponent, canActivate: [AuthGuard, UserGuard]  },

   // ✅ Profile routes
  { path: 'profile',         component: ProfileComponent, canActivate: [AuthGuard] },        // own profile
  { path: 'profile/:id',     component: ProfileComponent, canActivate: [AuthGuard] },        // admin view

  { path: 'match-resume/:id', component: ResumeMatcherComponent, canActivate: [AuthGuard] },

  { path: 'admin/dashboard', component: AdminDashboardComponent, canActivate: [AuthGuard] },
  { path: 'admin/post-job', component: PostJobComponent, canActivate: [AuthGuard] },
  { path: 'admin/recruiter-profile', component: AdminRecruiterComponent, canActivate: [AuthGuard] },
  // ✅ Add this line — it was missing
{ path: 'admin/edit-job/:id', component: PostJobComponent, canActivate: [AuthGuard] },
  { path: 'admin/applicants/:id', component: ApplicantsComponent, canActivate: [AuthGuard] }

];
  

  
  
  

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
