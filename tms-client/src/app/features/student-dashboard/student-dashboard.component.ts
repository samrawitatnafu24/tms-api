import { Component, signal, computed } from "@angular/core";
import { CourseCardComponent } from "../../ui/course-card/course-card.component";
import { Course } from "../../models/course.model";

@Component({
  selector: "app-student-dashboard",
  standalone: true,
  imports: [CourseCardComponent],
  templateUrl: "./student-dashboard.component.html",
  styleUrl: "./student-dashboard.component.scss"
})
export class StudentDashboardComponent {
  // Baseline Exercise 1 State Nodes
  studentName = signal("Liya Kebede");
  earnedCredits = signal(45);

  // Exercise 2 State Node for Selected Tracking
  selectedCourse = signal<Course | null>(null);

  // ✅ EXERCISE 3 VECTOR STATE FEED: Replaces single mock course with a dynamic multi-row list array
  availableCourses = signal<Course[]>([
    {
      id: 1,
      title: "Advanced Java Services",
      code: "CSE-101",
      maxCapacity: 30,
      enrollmentCount: 10,
    },
    {
      id: 2,
      title: "Angular UI Lab",
      code: "CSE-210",
      maxCapacity: 25,
      enrollmentCount: 25, // Will trigger the locked out-of-stock / full status badge automatically
    },
    {
      id: 3,
      title: "Database Design",
      code: "CSE-305",
      maxCapacity: 20,
      enrollmentCount: 18,
    },
    {
      id: 4,
      title: "API Security Workshop",
      code: "CSE-420",
      maxCapacity: 40,
      enrollmentCount: 15,
    },
  ]);

  graduationStatus = computed(() =>
    this.earnedCredits() >= 120 ? "Eligible for Graduation" : "In Progress"
  );

  registerForClass() {
    this.earnedCredits.update((current) => current + 3);
  }

  handleEnroll(course: Course) {
    this.selectedCourse.set(course);
    console.log('Enrollment requested for:', course.title);
  }
}
