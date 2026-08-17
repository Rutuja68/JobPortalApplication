import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';



import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { NavbarComponent } from './components/shared/navbar/navbar.component';
import { LoginComponent } from './components/auth/login/login.component';
import { RegisterComponent } from './components/auth/register/register.component';
import { JobListComponent } from './components/jobs/job-list/job-list.component';
import { JobDetailComponent } from './components/jobs/job-detail/job-detail.component';
import { ApplyComponent } from './components/apply/apply/apply.component';
import { MyApplicationsComponent } from './components/apply/my-applications/my-applications.component';
import { AdminDashboardComponent } from './components/admin/admin-dashboard/admin-dashboard.component';
import { PostJobComponent } from './components/admin/post-job/post-job.component';
import { ApplicantsComponent } from './components/admin/applicants/applicants.component';
import { NotificationComponent } from './components/notification/notification.component';
import { SaveJobComponent } from './components/jobs/save-job/save-job.component';
import { AuthInterceptor } from './guards/auth.interceptor';
import { ProfileComponent } from './components/profile/profile.component';
import { ResumeMatcherComponent } from './components/resume-matcher/resume-matcher.component';
import { AdminRecruiterComponent } from './components/admin/admin-recruiter/admin-recruiter.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';

@NgModule({
  declarations: [
    AppComponent,
    NavbarComponent,
    LoginComponent,
    RegisterComponent,
    JobListComponent,
    JobDetailComponent,
    ApplyComponent,
    MyApplicationsComponent,
    AdminDashboardComponent,
    PostJobComponent,
    ApplicantsComponent,
    NotificationComponent,
    SaveJobComponent,
    ProfileComponent,
    ResumeMatcherComponent,
    AdminRecruiterComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    HttpClientModule,
    BrowserAnimationsModule,
    MatFormFieldModule,
MatInputModule,
MatButtonModule,
MatIconModule,
MatProgressSpinnerModule,
MatCardModule,
MatChipsModule,
MatDividerModule,
MatTableModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,    // ✅ register interceptor
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
