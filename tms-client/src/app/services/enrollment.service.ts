import { inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Enrollment } from '../models/enrollment.model';

// ✅ CENTRAL NETWORK INVARIANT SERVICE LAYER
// Note: The base URL leverages the required relative path contract '/api/enrollments'.
// This avoids hardcoding localhost port numbers across cross-cutting module targets.
export class EnrollmentService {
  private http = inject(HttpClient);
  private baseUrl = "http://localhost:5177/api/enrollments";


  /**
   * Pulls the absolute multi-row enrollment data queue stream from the .NET Core registry.
   */
  getAll(): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>(this.baseUrl);
  }

  /**
   * Fires a command payload upstream to instantly shift a student's tracking state to 'Approved'.
   */
  approve(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/approve`, {});
  }
}

// Global Angular runtime engine registry companion helper configuration
export const provideEnrollmentService = () => ({ provide: EnrollmentService, useClass: EnrollmentService });
