import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AttestationTemplate,
  GenerateAttestationRequest,
  AttestationHistory,
  AttestationSearchRequest,
  PagedResult
} from '../models/attestation.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AttestationService {
  private readonly apiUrl = `${environment.apiUrl}/attestations`;

  constructor(private http: HttpClient) {}

  getTemplates(): Observable<AttestationTemplate[]> {
    return this.http.get<AttestationTemplate[]>(`${this.apiUrl}/templates`);
  }

  generateAttestation(request: GenerateAttestationRequest): Observable<Blob> {
    return this.http.post(`${this.apiUrl}/generate`, request, {
      responseType: 'blob'
    });
  }

  getHistory(limit: number = 10): Observable<AttestationHistory[]> {
    const params = new HttpParams().set('limit', limit.toString());
    return this.http.get<AttestationHistory[]>(`${this.apiUrl}/history`, { params });
  }

  searchHistory(request: AttestationSearchRequest): Observable<PagedResult<AttestationHistory>> {
    return this.http.post<PagedResult<AttestationHistory>>(`${this.apiUrl}/search`, request);
  }

  downloadAttestation(blob: Blob, filename: string): void {
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    window.URL.revokeObjectURL(url);
  }
}
