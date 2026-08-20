import { Routes } from "@angular/router";

export const routes: Routes = [
  {
    path: "dashboard",
    loadComponent: () =>
      import("./features/student-dashboard/student-dashboard.component").then(
        (m) => m.StudentDashboardComponent
      ),
  },
  {
    // ✅ NEW INTERRUPT ROUTE: Registers the high-performance deferred instructor panel gateway path
    path: "instructor",
    loadComponent: () =>
      import("./features/instructor-dashboard/instructor-dashboard.component").then(
        (m) => m.InstructorDashboardComponent
      ),
  },
  { path: "", redirectTo: "dashboard", pathMatch: "full" },
];
