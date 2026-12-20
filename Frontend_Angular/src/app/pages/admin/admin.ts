import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './admin.html',
  styleUrl: './admin.css'
})
export class Admin implements OnInit {
  reports: any[] = [];
  investigators: any[] = [];
  selectedReportId = '';
  isDarkMode = false;
  alertMessage = '';

  formData = {
    status: 'قيد الانتظار',
    caseStage: '',
    notes: '',
    investigatorId: ''
  };

  constructor(
    private api: ApiService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'dark') {
      this.isDarkMode = true;
      document.documentElement.setAttribute('data-theme', 'dark');
    }

    this.api.getReports().subscribe({
      next: (data) => {
        this.reports = data;
        this.cdr.detectChanges();
      }
    });

    this.api.getInvestigators().subscribe({
      next: (data) => {
        this.investigators = data;
        this.cdr.detectChanges();
      }
    });
  }

  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    const theme = this.isDarkMode ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem('theme', theme);
  }

  onSelectReport(): void {
    const rep = this.reports.find(r => r.reportId === this.selectedReportId);
    if (rep) {
      this.formData.status = rep.status || 'قيد الانتظار';
      this.formData.caseStage = rep.caseStage || '';
      this.formData.notes = rep.notes || '';
      this.formData.investigatorId = rep.investigatorId || '';
    }
    this.alertMessage = '';
  }

  saveChanges(): void {
    if (!this.selectedReportId) return;

    this.api.updateReportAdmin(this.selectedReportId, this.formData).subscribe({
      next: () => {
        this.alertMessage = 'تم حفظ التحديثات بنجاح في قاعدة البيانات!';
        const rep = this.reports.find(r => r.reportId === this.selectedReportId);
        if (rep) Object.assign(rep, this.formData);
        this.cdr.detectChanges();
      },
      error: () => {
        this.alertMessage = 'حدث خطأ أثناء الحفظ.';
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