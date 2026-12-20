import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './chat.html',
  styleUrl: './chat.css'
})
export class Chat implements OnInit {
  user: any = null;
  reports: any[] = [];
  selectedReportId = '';
  messages: any[] = [];
  newMessageText = '';
  isDarkMode = false;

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
        if (this.user?.userType === 'victim' && this.user?.userId) {
          this.reports = data.filter((r: any) => r.userId === this.user.userId);
        } else {
          this.reports = data;
        }
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في جلب البلاغات:', err)
    });
  }

  onSelectReport(): void {
    if (!this.selectedReportId) {
      this.messages = [];
      return;
    }
    this.api.getMessages(this.selectedReportId).subscribe({
      next: (data) => {
        this.messages = data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في جلب الرسائل:', err)
    });
  }

  sendMsg(): void {
    if (!this.newMessageText.trim() || !this.selectedReportId) return;

    const payload = {
      reportId: this.selectedReportId,
      senderId: this.user?.userId || 'unknown',
      messageText: this.newMessageText.trim()
    };

    this.api.sendMessage(payload).subscribe({
      next: (savedMsg) => {
        this.messages.push(savedMsg);
        this.newMessageText = '';
        this.cdr.detectChanges();
      },
      error: (err) => console.error('خطأ في إرسال الرسالة:', err)
    });
  }

  goBack(event: Event): void {
    event.preventDefault();
    if (this.user?.userType === 'investigator') {
      this.router.navigate(['/investigator']);
    } else {
      this.router.navigate(['/victim']);
    }
  }

  logout(event: Event): void {
    event.preventDefault();
    localStorage.removeItem('user');
    this.router.navigate(['/']);
  }
}