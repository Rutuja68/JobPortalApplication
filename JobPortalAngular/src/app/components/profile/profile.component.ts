import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProfileService } from 'src/app/services/profile.service';
import { AuthService } from 'src/app/services/auth.service';
import {
  UserProfile, UserEducation, UserExperience,
  UserProject, EducationDto, ExperienceDto, ProjectDto
} from 'src/app/models/models';
import { Router } from '@angular/router';


 

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  profile: UserProfile | null = null;
  loading = true;
  isOwnProfile = false;
  apiBase = 'http://localhost:54571';
 
  // Edit mode flags
  editingBasic = false;
  editingAbout = false;
  editingSkills = false;
 
  // Forms
  basicForm: any = {};
  aboutForm = '';
  skillsInput = '';
  newSkill = '';
 
  // Education
  showEduForm = false;
  editingEduId: number | null = null;
  eduForm: EducationDto = this.emptyEdu();
 
  // Experience
  showExpForm = false;
  editingExpId: number | null = null;
  expForm: ExperienceDto = this.emptyExp();
 
  // Projects
  showProjForm = false;
  editingProjId: number | null = null;
  projForm: ProjectDto = this.emptyProj();
 
  // Messages
  successMsg = '';
  errorMsg = '';
 
  constructor(
    private profileService: ProfileService,
    public auth: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {}
 
  ngOnInit(): void {
    // ✅ Admin should not see user profile — redirect to recruiter profile
  if (this.auth.isAdmin) {
    this.router.navigate(['/admin/recruiter-profile']);
    return;
  }
    const paramId = this.route.snapshot.paramMap.get('id');
    if (paramId) {
      // Admin viewing someone else's profile
      this.profileService.getProfileById(+paramId).subscribe({
        next: (p) => { this.profile = p; this.loading = false; this.initForms(); },
        error: () => { this.loading = false; }
      });
      this.isOwnProfile = false;
    } else {
      // User viewing their own profile
      this.profileService.getMyProfile().subscribe({
        next: (p) => { this.profile = p; this.loading = false; this.initForms(); },
        error: () => { this.loading = false; }
      });
      this.isOwnProfile = true;
    }
  }
 
  initForms(): void {
    if (!this.profile) return;
    this.basicForm = {
      name: this.profile.name,
      phone: this.profile.phone || '',
      location: this.profile.location || '',
      linkedInUrl: this.profile.linkedInUrl || '',
      gitHubUrl: this.profile.gitHubUrl || ''
    };
    this.aboutForm = this.profile.about || '';
    this.skillsInput = this.profile.skills || '';
  }
 
  // ── Photo upload ─────────────────────────────────────────
  onPhotoSelect(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;
    this.profileService.uploadPhoto(file).subscribe({
      next: (res) => {
        if (this.profile) this.profile.profilePhoto = res.photoUrl;
        this.showSuccess('Profile photo updated!');
      },
      error: () => this.showError('Photo upload failed.')
    });
  }
 
  // ── Resume upload ────────────────────────────────────────
  onResumeSelect(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;
    this.profileService.uploadResume(file).subscribe({
      next: (res) => {
        if (this.profile) this.profile.resumeFile = res.resumeUrl;
        this.showSuccess('Resume uploaded!');
      },
      error: () => this.showError('Resume upload failed.')
    });
  }
 
  // ── Basic info ───────────────────────────────────────────
  saveBasic(): void {
    this.profileService.updateBasic({
      ...this.basicForm,
      about: this.profile?.about,
      skills: this.profile?.skills
    }).subscribe({
      next: () => {
        if (this.profile) Object.assign(this.profile, this.basicForm);
        this.editingBasic = false;
        this.showSuccess('Basic info updated!');
      },
      error: () => this.showError('Update failed.')
    });
  }
 
  // ── About ────────────────────────────────────────────────
  saveAbout(): void {
    this.profileService.updateBasic({
      name: this.profile!.name,
      about: this.aboutForm,
      skills: this.profile?.skills
    }).subscribe({
      next: () => {
        if (this.profile) this.profile.about = this.aboutForm;
        this.editingAbout = false;
        this.showSuccess('About updated!');
      },
      error: () => this.showError('Update failed.')
    });
  }
 
  // ── Skills ───────────────────────────────────────────────
  addSkill(): void {
    if (!this.newSkill.trim()) return;
    const current = this.getSkillsArray();
    if (!current.includes(this.newSkill.trim())) {
      current.push(this.newSkill.trim());
      this.skillsInput = current.join(',');
    }
    this.newSkill = '';
  }
 
  removeSkill(skill: string): void {
    const updated = this.getSkillsArray().filter(s => s !== skill);
    this.skillsInput = updated.join(',');
  }
 
  saveSkills(): void {
    this.profileService.updateBasic({
      name: this.profile!.name,
      about: this.profile?.about,
      skills: this.skillsInput
    }).subscribe({
      next: () => {
        if (this.profile) this.profile.skills = this.skillsInput;
        this.editingSkills = false;
        this.showSuccess('Skills updated!');
      },
      error: () => this.showError('Update failed.')
    });
  }
 
  getSkillsArray(): string[] {
    if (!this.profile?.skills && !this.skillsInput) return [];
    const src = this.editingSkills ? this.skillsInput : this.profile?.skills || '';
    return src.split(',').map(s => s.trim()).filter(Boolean);
  }
 
  // ── Education ────────────────────────────────────────────
  openEduForm(edu?: UserEducation): void {
    this.showEduForm = true;
    if (edu) {
      this.editingEduId = edu.educationId!;
      this.eduForm = { ...edu } as EducationDto;
    } else {
      this.editingEduId = null;
      this.eduForm = this.emptyEdu();
    }
  }
 
  saveEducation(): void {
    if (this.editingEduId) {
      this.profileService.updateEducation(this.editingEduId, this.eduForm).subscribe({
        next: () => { this.reloadProfile(); this.showEduForm = false; this.showSuccess('Education updated!'); },
        error: () => this.showError('Failed.')
      });
    } else {
      this.profileService.addEducation(this.eduForm).subscribe({
        next: () => { this.reloadProfile(); this.showEduForm = false; this.showSuccess('Education added!'); },
        error: () => this.showError('Failed.')
      });
    }
  }
 
  deleteEducation(id: number): void {
    if (!confirm('Remove this education?')) return;
    this.profileService.deleteEducation(id).subscribe({
      next: () => { this.reloadProfile(); this.showSuccess('Removed.'); },
      error: () => this.showError('Failed.')
    });
  }
 
  // ── Experience ───────────────────────────────────────────
  openExpForm(exp?: UserExperience): void {
    this.showExpForm = true;
    if (exp) {
      this.editingExpId = exp.experienceId!;
      this.expForm = { ...exp } as ExperienceDto;
    } else {
      this.editingExpId = null;
      this.expForm = this.emptyExp();
    }
  }
 
  saveExperience(): void {
    if (this.editingExpId) {
      this.profileService.updateExperience(this.editingExpId, this.expForm).subscribe({
        next: () => { this.reloadProfile(); this.showExpForm = false; this.showSuccess('Experience updated!'); },
        error: () => this.showError('Failed.')
      });
    } else {
      this.profileService.addExperience(this.expForm).subscribe({
        next: () => { this.reloadProfile(); this.showExpForm = false; this.showSuccess('Experience added!'); },
        error: () => this.showError('Failed.')
      });
    }
  }
 
  deleteExperience(id: number): void {
    if (!confirm('Remove this experience?')) return;
    this.profileService.deleteExperience(id).subscribe({
      next: () => { this.reloadProfile(); this.showSuccess('Removed.'); },
      error: () => this.showError('Failed.')
    });
  }
 
  // ── Projects ─────────────────────────────────────────────
  openProjForm(proj?: UserProject): void {
    this.showProjForm = true;
    if (proj) {
      this.editingProjId = proj.projectId!;
      this.projForm = { ...proj } as ProjectDto;
    } else {
      this.editingProjId = null;
      this.projForm = this.emptyProj();
    }
  }
 
  saveProject(): void {
    if (this.editingProjId) {
      this.profileService.updateProject(this.editingProjId, this.projForm).subscribe({
        next: () => { this.reloadProfile(); this.showProjForm = false; this.showSuccess('Project updated!'); },
        error: () => this.showError('Failed.')
      });
    } else {
      this.profileService.addProject(this.projForm).subscribe({
        next: () => { this.reloadProfile(); this.showProjForm = false; this.showSuccess('Project added!'); },
        error: () => this.showError('Failed.')
      });
    }
  }
 
  deleteProject(id: number): void {
    if (!confirm('Remove this project?')) return;
    this.profileService.deleteProject(id).subscribe({
      next: () => { this.reloadProfile(); this.showSuccess('Removed.'); },
      error: () => this.showError('Failed.')
    });
  }
 
  // ── Helpers ──────────────────────────────────────────────
  reloadProfile(): void {
    if (this.isOwnProfile) {
      this.profileService.getMyProfile().subscribe(p => this.profile = p);
    }
  }
 
  getPhotoUrl(): string {
    if (this.profile?.profilePhoto)
      return this.apiBase + this.profile.profilePhoto;
    return '';
  }
 
  getInitials(): string {
    if (!this.profile?.name) return '?';
    return this.profile.name.split(' ')
      .map(w => w[0]).join('').toUpperCase().slice(0, 2);
  }
 
  formatDate(dateStr?: string): string {
    if (!dateStr) return '';
    return new Date(dateStr).toLocaleDateString('en-IN', {
      month: 'short', year: 'numeric'
    });
  }
 
  showSuccess(msg: string): void {
    this.successMsg = msg;
    this.errorMsg = '';
    setTimeout(() => this.successMsg = '', 3000);
  }
 
  showError(msg: string): void {
    this.errorMsg = msg;
    setTimeout(() => this.errorMsg = '', 3000);
  }
 
  emptyEdu(): EducationDto {
    return { degree: '', college: '', startYear: 2020, endYear: undefined, isCurrently: false, grade: '' };
  }
 
  emptyExp(): ExperienceDto {
    return { company: '', role: '', startDate: '', endDate: '', isCurrently: false, description: '' };
  }
 
  emptyProj(): ProjectDto {
    return { title: '', description: '', techStack: '', projectUrl: '', gitHubUrl: '' };
  }

  
}
