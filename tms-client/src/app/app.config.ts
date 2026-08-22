import { ApplicationConfig, provideZonelessChangeDetection } from "@angular/core";
import { provideRouter, withComponentInputBinding } from "@angular/router";
import { provideHttpClient, withInterceptors, withXsrfConfiguration } from "@angular/common/http"; // LAB 2 FIX: Added missing HTTP features
import { provideAnimations } from "@angular/platform-browser/animations";
import { routes } from "./app.routes";

// ✅ ALL SERVICE PIPELINES REGISTERED GLOBALLY
import { EnrollmentService } from "./services/enrollment.service";
import { CourseService } from "./services/course.service"; 
import { credentialsInterceptor } from "./interceptors/credentials.interceptor"; // LAB 2 FIX: Imported credentials interceptor

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideRouter(routes, withComponentInputBinding()),
    
    // LAB 2 FIX: Upgraded HttpClient configuration layout
    provideHttpClient(
      // 1. Force the client to include HttpOnly cookies automatically
      withInterceptors([credentialsInterceptor]),
      // 2. Automatically copy the backend's XSRF-TOKEN cookie into outbound headers
      withXsrfConfiguration({
        cookieName: 'XSRF-TOKEN',
        headerName: 'X-XSRF-TOKEN',
      })
    ),
    
    provideAnimations(),
    
    // ✅ ACTIVE DEPENDENCY CHANNELS
    EnrollmentService,
    CourseService 
  ],
};
