import { Component, OnInit } from '@angular/core';
import { CommonModule as CM } from '@angular/common';
import { FormsModule as FM } from '@angular/forms';
import { Router as R, RouterLink as RL } from '@angular/router';
import { AuthService as AS } from 'src/app/services/auth.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';


@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent{

  form = { name: '', email: '', password: '', phone: '' };
  loading = false; errorMsg = ''; successMsg = '';
  showPass = false;

  constructor(private auth: AS, private router: R) {}

  onRegister() {
    this.loading = true; this.errorMsg = '';
    this.auth.register(this.form).subscribe({
      next: () => {
        this.loading = false;
        this.successMsg = 'Account created! Redirecting to login...';
        setTimeout(() => this.router.navigate(['/login']), 1500);
      },
      error: () => {
        this.loading = false;
        this.errorMsg = 'Registration failed. Email may already be in use.';
      }
    });
  }

}
