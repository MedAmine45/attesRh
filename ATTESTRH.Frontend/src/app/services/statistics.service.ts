import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  StatisticsRequest,
  AccessStatistics,
  AttestationStatistics
} from '../models/statistics.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class StatisticsService {
  private readonly apiUrl = `${environment.apiUrl}/statistics`;

  constructor(private http: HttpClient) {}

  getAccessStatistics(request: StatisticsRequest): Observable<AccessStatistics> {
    return this.http.post<AccessStatistics>(`${this.apiUrl}/access`, request);
  }

  getAttestationStatistics(request: StatisticsRequest): Observable<AttestationStatistics> {
    return this.http.post<AttestationStatistics>(`${this.apiUrl}/attestations`, request);
  }

  exportStatistics(request: StatisticsRequest): Observable<Blob> {
    return this.http.post(`${this.apiUrl}/export`, request, {
      responseType: 'blob'
    });
  }

  downloadExport(blob: Blob, filename: string): void {
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    window.URL.revokeObjectURL(url);
  }
}
