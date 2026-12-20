import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = 'http://localhost:5179/api';

  constructor(private http: HttpClient) { }

  login(credentials: { email: string; password: string }): Observable<any> {
    return this.http.post(this.baseUrl + '/Auth/login', credentials);
  }

  register(userData: any): Observable<any> {
    return this.http.post(this.baseUrl + '/Auth/register', userData);
  }

  getReports(): Observable<any[]> {
    return this.http.get<any[]>(this.baseUrl + '/Reports');
  }

  createReport(reportData: any): Observable<any> {
    return this.http.post(this.baseUrl + '/Reports', reportData);
  }

  updateReportStatus(reportId: string, newStatus: string): Observable<any> {
    return this.http.put(this.baseUrl + '/Reports/' + reportId + '/status', { status: newStatus });
  }

  updateReportAdmin(reportId: string, data: any): Observable<any> {
    return this.http.put(this.baseUrl + '/Reports/' + reportId + '/admin', data);
  }

  getMessages(reportId: string): Observable<any[]> {
    return this.http.get<any[]>(this.baseUrl + '/Messages/' + reportId);
  }

  sendMessage(msgData: { reportId: string; senderId: string; messageText: string }): Observable<any> {
    return this.http.post(this.baseUrl + '/Messages', msgData);
  }

  getInvestigators(): Observable<any[]> {
    return this.http.get<any[]>(this.baseUrl + '/Analysis/investigators');
  }

  getAnalyses(): Observable<any[]> {
    return this.http.get<any[]>(this.baseUrl + '/Analysis');
  }

  saveAnalysis(data: any): Observable<any> {
    return this.http.post(this.baseUrl + '/Analysis', data);
  }
}