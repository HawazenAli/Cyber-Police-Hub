import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-investigator',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './investigator.html',
  styleUrl: './investigator.css'
})
export class Investigator implements OnInit {
  user: any = null;
  allReports: any[] = [];
  filteredReports: any[] = [];
  searchQuery = '';
  activeFilter = 'all';
  isDarkMode = false;

  statTotal = 0;
  statNew = 0;
  statInvestigating = 0;
  statDone = 0;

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

  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    const theme = this.isDarkMode ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem('theme', theme);
  }

  loadReports(): void {
    this.api.getReports().subscribe({
      next: (data) => {
        this.allReports = data;
        this.calculateStats();
        this.applyFilters();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في جلب البلاغات:', err)
    });
  }

  calculateStats(): void {
    this.statTotal = this.allReports.length;
    this.statNew = this.allReports.filter(r => !r.status || r.status === 'قيد الانتظار' || r.status === 'جديد').length;
    this.statInvestigating = this.allReports.filter(r => r.status === 'تحت التحقيق').length;
    this.statDone = this.allReports.filter(r => r.status === 'منتهي').length;
  }

  setFilter(filter: string, scrollToList = false): void {
    this.activeFilter = filter;
    this.applyFilters();
    if (scrollToList) {
      const el = document.getElementById('reportsSection');
      if (el) {
        el.scrollIntoView({ behavior: 'smooth' });
      }
    }
  }

  applyFilters(): void {
    this.filteredReports = this.allReports.filter(rep => {
      const status = rep.status || 'قيد الانتظار';
      const matchesFilter =
        this.activeFilter === 'all' ||
        (this.activeFilter === 'new' && (status === 'قيد الانتظار' || status === 'جديد')) ||
        (this.activeFilter === 'investigating' && status === 'تحت التحقيق') ||
        (this.activeFilter === 'solved' && status === 'منتهي');

      const query = this.searchQuery.trim().toLowerCase();
      const matchesSearch =
        !query ||
        (rep.reportType && rep.reportType.toLowerCase().includes(query)) ||
        (rep.description && rep.description.toLowerCase().includes(query)) ||
        (rep.notes && rep.notes.toLowerCase().includes(query));

      return matchesFilter && matchesSearch;
    });
  }

  changeStatus(report: any, newStatus: string): void {
    this.api.updateReportStatus(report.reportId, newStatus).subscribe({
      next: () => {
        report.status = newStatus;
        this.calculateStats();
        this.applyFilters();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في تحديث الحالة:', err)
    });
  }

  getStatusClass(status: string): string {
    if (status === 'منتهي') return 'status-done';
    if (status === 'تحت التحقيق') return 'status-investigating';
    return 'status-new';
  }

  getPriorityLabel(rep: any): string {
    if (rep.priority === 'عالية' || rep.priority === 'خطر' || rep.reportType === 'ابتزاز إلكتروني') return 'خطر';
    if (rep.priority === 'منخفضة' || rep.priority === 'عادي') return 'عادي';
    return 'متوسط';
  }

  getPriorityClass(rep: any): string {
    const label = this.getPriorityLabel(rep);
    if (label === 'خطر') return 'prio-high';
    if (label === 'متوسط') return 'prio-med';
    return 'prio-low';
  }

  logout(event: Event): void {
    event.preventDefault();
    localStorage.removeItem('user');
    this.router.navigate(['/']);
  }
}