import { inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { map } from "rxjs/operators";
import { Course, CourseDetail, PagedResponse } from "../models/course.model";

// ✅ MODERN SINGLETON METADATA LAYER: Shared uniformly across all dashboard nodes
// If your Angular compiler requires the traditional decorator syntax, you can write: @Injectable({ providedIn: 'root' })
export class CourseService {
  private http = inject(HttpClient);
  
  // 🚀 ADAPTIVE BACKEND GATEWAY LINK: Maps directly to your local running .NET API port boundary
  private baseUrl = "http://localhost:5134/api/medicines"; // Swapped out with your active running medicines ledger address

  /**
   * Fetches paged data streams and cleanly unwraps the matching payload array.
   */
  getAll(page = 1, pageSize = 50): Observable<Course[]> {
    return this.http
      .get<PagedResponse<Course>>(this.baseUrl, {
        params: { page: page.toString(), pageSize: pageSize.toString() },
      })
      .pipe(
        // Maps incoming paged ledger collections directly down to an array matrix stream
        map((response: any) => {
          // Gracefully falls back across M6/M7 naming variations (items vs data)
          return response.items || response.data || response;
        })
      );
  }

  /**
   * Pulls detailed structural contracts for a single specific identifier token asset.
   */
  getById(id: string): Observable<CourseDetail> {
    return this.http.get<CourseDetail>(`${this.baseUrl}/${id}`);
  }
}

// Global Angular runtime registry hook helper configuration
export const provideCourseService = () => ({ provide: CourseService, useClass: CourseService });
