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
    // ✅ PARAMETRIC ROUTE REGISTRY: Maps numeric identifiers safely into the UI framework
    path: "courses/:id",
    loadComponent: () =>
      import("./features/course-detail/course-detail.component").then(
        (m) => m.CourseDetailComponent
      ),
  },
  { path: "", redirectTo: "dashboard", pathMatch: "full" },
];
