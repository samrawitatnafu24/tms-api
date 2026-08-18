import { Component, signal, computed } from "@angular/core";

@Component({
  selector: "app-student-dashboard",
  standalone: true,
  templateUrl: "./student-dashboard.component.html",
  styleUrl: "./student-dashboard.component.scss"
})
export class StudentDashboardComponent {
  // ✅ REACTIVE STATE SEEDS: Creates observable, high-performance tracking nodes
  studentName = signal("Liya Kebede");
  earnedCredits = signal(45);

  // ✅ DERIVED CALCULATOR LOOP: Updates read-only streams automatically upon value shifts
  graduationStatus = computed(() =>
    this.earnedCredits() >= 120 ? "Eligible for Graduation" : "In Progress"
  );

  // ✅ EVENT HANDLER: Updates the immutable variable payload safely using a lambda updater
  registerForClass() {
    this.earnedCredits.update((current) => current + 3);
  }
}
