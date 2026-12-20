import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  isRegisterMode = false;
  alertMessage = '';
  isError = false;

  // بيانات تسجيل الدخول
  loginData = {
    email: '',
    password: '',
    role: 'victim'
  };

  // بيانات إنشاء الحساب
  registerData = {
    fullName: '',
    email: '',
    passwordHash: '',
    userType: 'victim',
    residencyStatus: 'سعودي',
    nationalId: '',
    iqamaNumber: '',
    badgeNumber: '',
    department: ''
  };

  constructor(private api: ApiService, private router: Router) {}

  toggleMode(register: boolean, event: Event) {
    event.preventDefault();
    this.isRegisterMode = register;
    this.alertMessage = '';
  }

  onLogin() {
    this.alertMessage = '';
    this.api.login({ email: this.loginData.email, password: this.loginData.password }).subscribe({
      next: (res) => {
        localStorage.setItem('user', JSON.stringify(res));
        const role = res.userType || this.loginData.role;
        if (role === 'investigator') {
          this.router.navigate(['/investigator']);
        } else if (role === 'admin') {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/victim']);
        }
      },
      error: (err) => {
        this.isError = true;
        this.alertMessage = err.error?.message || 'فشل تسجيل الدخول، تأكد من البيانات';
      }
    });
  }

  onRegister() {
    this.alertMessage = '';
    this.api.register(this.registerData).subscribe({
      next: () => {
        this.isError = false;
        this.alertMessage = 'تم إنشاء الحساب بنجاح! يمكنك تسجيل الدخول الآن.';
        this.isRegisterMode = false;
      },
      error: (err) => {
        this.isError = true;
        this.alertMessage = err.error?.message || 'حدث خطأ أثناء إنشاء الحساب';
      }
    });
  }
}