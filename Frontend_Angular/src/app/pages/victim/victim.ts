import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-victim',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './victim.html',
  styleUrl: './victim.css'
})
export class Victim implements OnInit {
  user: any = null;
  reports: any[] = [];
  activeTab: 'new' | 'list' = 'new';
  alertMessage = '';
  isError = false;
  isSubmitting = false;
  isDarkMode = false;

  newReport = {
    reportType: 'ابتزاز إلكتروني',
    platform: '',
    otherPlatform: '',
    description: '',
    financialAmount: 0,
    residencyStatus: 'سعودي',
    iqamaNumber: '',
    suspectLink: ''
  };

  constructor(
    private api: ApiService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const savedUser = localStorage.getItem('user');
    if (savedUser) {
      this.user = JSON.parse(savedUser);
    }

    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'dark') {
      this.isDarkMode = true;
      document.documentElement.setAttribute('data-theme', 'dark');
    }

    this.loadReports();
  }

  switchTab(tab: 'new' | 'list', event: Event): void {
    event.preventDefault();
    this.activeTab = tab;
    if (tab === 'list') {
      this.loadReports();
    }
  }

  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    const theme = this.isDarkMode ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem('theme', theme);
  }

  loadReports(): void {
    this.api.getReports().subscribe({
      next: (data) => {
        if (this.user?.userId) {
          this.reports = data.filter((r: any) => r.userId === this.user.userId);
        } else {
          this.reports = data;
        }
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في جلب البلاغات:', err)
    });
  }

  submitReport(): void {
    if (!this.newReport.description.trim()) {
      this.isError = true;
      this.alertMessage = 'يرجى كتابة وصف البلاغ';
      return;
    }

    this.isSubmitting = true;
    this.alertMessage = '';

    const residencyInfo = this.newReport.residencyStatus === 'غير سعودي'
      ? 'غير سعودي - إقامة: ' + this.newReport.iqamaNumber
      : 'سعودي';

    // دمج اسم المنصة (إن اختيرت) مع رابط/حساب المبتز ليظهر بوضوح للمحقق
    const chosenPlatform = this.newReport.platform === 'أخرى'
      ? this.newReport.otherPlatform
      : this.newReport.platform;

    let fullNotes = '';
    if (chosenPlatform) fullNotes += 'المنصة: ' + chosenPlatform;
    if (this.newReport.suspectLink) {
      fullNotes += (fullNotes ? ' | ' : '') + 'الحساب: ' + this.newReport.suspectLink;
    }

    const payload = {
      userId: this.user?.userId || null,
      reportType: this.newReport.reportType,
      description: this.newReport.description,
      financialAmount: Number(this.newReport.financialAmount) || 0,
      residencyInfo: residencyInfo,
      suspectLink: fullNotes
    };

    this.api.createReport(payload).subscribe({
      next: () => {
        this.isError = false;
        this.alertMessage = 'تم تقديم البلاغ بنجاح وحفظه في النظام!';
        this.isSubmitting = false;
        this.newReport.platform = '';
        this.newReport.otherPlatform = '';
        this.newReport.description = '';
        this.newReport.financialAmount = 0;
        this.newReport.suspectLink = '';
        this.loadReports();
        this.activeTab = 'list';
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isError = true;
        this.isSubmitting = false;
        this.alertMessage = err.error?.message || 'حدث خطأ أثناء إرسال البلاغ';
        this.cdr.detectChanges();
      }
    });
  }

  logout(event: Event): void {
    event.preventDefault();
    localStorage.removeItem('user');
    this.router.navigate(['/']);
  }
}