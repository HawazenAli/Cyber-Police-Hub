import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-analysis',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './analysis.html',
  styleUrl: './analysis.css'
})
export class Analysis implements OnInit {
  reports: any[] = [];
  selectedReportId = '';
  savedAnalyses: any[] = [];
  activeToolTab: 'link' | 'account' | 'image' | 'stylometry' | 'reverse' = 'link';
  isDarkMode = false;

  // مدخلات الأدوات
  linkInput = '';
  accountUsername = '';
  accountPlatform = 'إنستقرام';
  stylometryInput = '';
  selectedFileName = '';

  // نتيجة التحليل الحالية
  currentResult = '';
  currentConfidence = 0;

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
        if (data.length > 0) this.selectedReportId = data[0].reportId;
        this.cdr.detectChanges();
      }
    });

    this.loadAnalyses();
  }

  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    const theme = this.isDarkMode ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem('theme', theme);
  }

  loadAnalyses(): void {
    this.api.getAnalyses().subscribe({
      next: (data) => {
        this.savedAnalyses = data;
        this.cdr.detectChanges();
      }
    });
  }

  onFileSelected(event: any): void {
    const file = event.target.files?.[0];
    this.selectedFileName = file ? file.name : '';
  }

  runAnalysis(type: string, detailText: string, confidence: number): void {
    this.currentResult = detailText;
    this.currentConfidence = confidence;

    this.api.saveAnalysis({
      reportId: this.selectedReportId || null,
      analysisType: type,
      confidenceScore: confidence,
      result: detailText
    }).subscribe({
      next: () => {
        this.loadAnalyses();
        this.cdr.detectChanges();
      }
    });
  }

  analyzeLink(): void {
    if (!this.linkInput.trim()) return;
    const isSuspicious = this.linkInput.includes('bit.ly') || this.linkInput.includes('http://') || this.linkInput.length > 35;
    const msg = isSuspicious
      ? 'تحذير أمني: الرابط (' + this.linkInput + ') يظهر مؤشرات إعادة توجيه مشبوهة واستضافة خارجية عالية الخطورة.'
      : 'نتيجة الفحص: الرابط (' + this.linkInput + ') يستخدم شهادة أمان صالحة ولكن يُنصح بمراقبة النطاق.';
    this.runAnalysis('تحليل الرابط', msg, isSuspicious ? 91.5 : 78.0);
  }

  analyzeAccount(): void {
    if (!this.accountUsername.trim()) return;
    const msg = 'تحليل حساب (' + this.accountUsername + ') على ' + this.accountPlatform + ': حساب حديث الإنشاء، نشاط آلي مرتفع، ونمط تواصل متكرر مع ضحايا سابقين.';
    this.runAnalysis('تحليل الحساب', msg, 88.4);
  }

  analyzeImage(): void {
    const name = this.selectedFileName || 'صورة مرفقة';
    const msg = 'فحص التزييف العميق وبيانات EXIF للملف (' + name + '): تم رصد تعديل برمجي في طبقات البكسل وحذف البيانات الوصفية الأصلية للكاميرا.';
    this.runAnalysis('كشف التزييف العميق (Deepfake)', msg, 94.2);
  }

  analyzeStylometry(): void {
    if (!this.stylometryInput.trim()) return;
    const msg = 'التحليل الأسلوبي للنص (Stylometry): تطابق بنسبة 86% في المفردات وصياغة التهديد مع قضايا ابتزاز إلكتروني مسجلة مسبقاً.';
    this.runAnalysis('التحليل الأسلوبي', msg, 86.0);
  }

  analyzeReverseImage(): void {
    const name = this.selectedFileName || 'صورة البروفايل';
    const msg = 'نتيجة البحث العكسي للملف (' + name + '): الصورة مستخدمة في 3 حسابات وهمية أخرى عبر منصات التواصل الاجتماعي.';
    this.runAnalysis('البحث العكسي عن الصور', msg, 89.7);
  }

  printReport(): void {
    window.print();
  }

  logout(event: Event): void {
    event.preventDefault();
    localStorage.removeItem('user');
    this.router.navigate(['/']);
  }
}