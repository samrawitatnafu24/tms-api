import { ApplicationConfig, provideZonelessChangeDetection } from "@angular/core";
import { provideRouter, withComponentInputBinding } from "@angular/router";
import { provideHttpClient } from "@angular/common/http";
import { provideAnimations } from "@angular/platform-browser/animations";
import { routes } from "./app.routes";

// ✅ ALL SERVICE PIPELINES REGISTERED GLOBALLY
import { EnrollmentService } from "./services/enrollment.service";
import { CourseService } from "./services/course.service"; 

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(),
    provideAnimations(),
    
    // ✅ ACTIVE DEPENDENCY CHANNELS
    EnrollmentService,
    CourseService 
  ],
};
