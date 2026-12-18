import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  // رابط سيرفر الباك إند ASP.NET Core
  private baseUrl = 'http://localhost:5179/api';

  constructor(private http: HttpClient) { }

  // 1. تسجيل الدخول
  login(credentials: { email: string; password: string }): Observable<any> {
    return this.http.post(`${this.baseUrl}/Auth/login`, credentials);
  }

  // 2. إنشاء حساب جديد
  register(userData: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Auth/register`, userData);
  }

  // 3. جلب جميع البلاغات
  getReports(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Reports`);
  }

  // 4. إرسال بلاغ جديد
  createReport(reportData: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Reports`, reportData);
  }
}