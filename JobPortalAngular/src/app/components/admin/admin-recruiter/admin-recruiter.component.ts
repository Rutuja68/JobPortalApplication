import { Component, OnInit } from '@angular/core';
import { RecruiterProfile } from 'src/app/models/models';
import { RecruiterService } from 'src/app/services/recruiter.service';

@Component({
  selector: 'app-admin-recruiter',
  templateUrl: './admin-recruiter.component.html',
  styleUrls: ['./admin-recruiter.component.css']
})
export class AdminRecruiterComponent implements OnInit {

 apiBase = 'http://localhost:54571';
  successMsg = '';
  loading = false;
 
  form: Partial<RecruiterProfile> = {
    companyName: '',
    companyDescription: '',
    website: '',
    industry: '',
    location: ''
  };
 
  currentLogo: string | null = null;
 
  constructor(private recruiterService: RecruiterService) {}
 
  ngOnInit(): void {
    this.recruiterService.getProfile().subscribe({
      next: (res) => {
        if (res.exists && res.profile) {
          this.form = { ...res.profile };
          this.currentLogo = res.profile.companyLogo || null;
        }
      }
    });
  }
 
  onLogoSelect(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;
    this.recruiterService.uploadLogo(file).subscribe({
      next: (res) => {
        this.currentLogo = res.logoUrl;
        this.form.companyLogo = res.logoUrl;
        this.showSuccess('Logo uploaded!');
      }
    });
  }
 
  save(): void {
    if (!this.form.companyName?.trim()) return;
    this.loading = true;
    this.recruiterService.saveProfile(this.form).subscribe({
      next: () => {
        this.loading = false;
        this.showSuccess('Recruiter profile saved!');
      },
      error: () => { this.loading = false; }
    });
  }
 
  showSuccess(msg: string): void {
    this.successMsg = msg;
    setTimeout(() => this.successMsg = '', 3000);
  }
 
  getLogoUrl(): string {
    return this.currentLogo ? this.apiBase + this.currentLogo : '';
  }

}
