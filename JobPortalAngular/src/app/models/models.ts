// ── models/models.ts ─────────────────────────────────────────

export interface User {
  userId: number;
  name: string;
  email: string;
  role: string;
  phone?: string;
  profilePhoto?: string;
}

export interface AuthResponse {
  token: string;
  role: string;
  name: string;
  userId: number;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  name: string;
  email: string;
  password: string;
  phone?: string;
}

export interface Job {
  jobId: number;
  title: string;
  description: string;
  location: string;
  salary?: number;
  category: string;
  jobType: string;
  experience?: string;
  skills?: string;
  postedBy: number;
  postedByName?: string;
  isActive: boolean;
  createdDate: string;
  deadline?: string;
  totalApplicants?: number;
}

export interface JobDto {
  title: string;
  description: string;
  location: string;
  salary?: number;
  category: string;
  jobType: string;
  experience?: string;
  skills?: string;
  deadline?: string;
}

export interface Application {
  applicationId: number;
  jobId: number;
  jobTitle?: string;
  location?: string;
  userId: number;
  userName?: string;
  userEmail?: string;
  userPhone?: string;
  resumePath: string;
  coverLetter?: string;
  status: string;
  appliedDate: string;
  updatedDate?: string;
}

export interface AdminStats {
  totalJobs: number;
  totalUsers: number;
  totalApplications: number;
  totalHired: number;
}

export interface Notification {
  notifId: number;
  message: string;
  isRead: boolean;
  type: string;
  createdDate: string;
}

export interface SavedJob {
  savedJobId: number;
  jobId: number;
  jobTitle: string;
  location: string;
  category: string;
  jobType: string;
  salary: string;
  skills: string;
  savedDate: string;
}


// ============================================================
//  ADD THESE INTERFACES to your existing models/models.ts
//  (keep all your existing interfaces, just add these below)
// ============================================================

export interface UserEducation {
  educationId?: number;
  userId?: number;
  degree: string;
  college: string;
  startYear: number;
  endYear?: number;
  isCurrently: boolean;
  grade?: string;
}

export interface UserExperience {
  experienceId?: number;
  userId?: number;
  company: string;
  role: string;
  startDate: string;
  endDate?: string;
  isCurrently: boolean;
  description?: string;
}

export interface UserProject {
  projectId?: number;
  userId?: number;
  title: string;
  description?: string;
  techStack?: string;
  projectUrl?: string;
  gitHubUrl?: string;
}

export interface UserProfile {
  userId: number;
  name: string;
  email: string;
  phone?: string;
  profilePhoto?: string;
  location?: string;
  about?: string;
  skills?: string;
  resumeFile?: string;
  linkedInUrl?: string;
  gitHubUrl?: string;
  createdDate?: string;
  education: UserEducation[];
  experience: UserExperience[];
  projects: UserProject[];
}

export interface BasicInfoDto {
  name: string;
  phone?: string;
  location?: string;
  about?: string;
  skills?: string;
  linkedInUrl?: string;
  gitHubUrl?: string;
}

export interface EducationDto {
  degree: string;
  college: string;
  startYear: number;
  endYear?: number;
  isCurrently: boolean;
  grade?: string;
}

export interface ExperienceDto {
  company: string;
  role: string;
  startDate: string;
  endDate?: string;
  isCurrently: boolean;
  description?: string;
}

export interface ProjectDto {
  title: string;
  description?: string;
  techStack?: string;
  projectUrl?: string;
  gitHubUrl?: string;
}

export interface RecruiterProfile {
  recruiterProfileId: number;
  companyName: string;
  companyDescription?: string;
  companyLogo?: string;
  website?: string;
  industry?: string;
  location?: string;
}

export interface RecruiterResponse {
  exists: boolean;
  profile?: RecruiterProfile;
}
 