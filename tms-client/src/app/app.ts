import { Component, inject, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { EnrollmentStore } from './store/enrollment.store';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: '<router-outlet />',
  styles: []
})
export class AppComponent implements OnInit {
  private store = inject(EnrollmentStore);

  ngOnInit() {
    // ✅ RUNTIME INITIALIZATION MATRIX: Fires loaders and connects persistent sockets simultaneously on boot up
    this.store.loadEnrollments();
    this.store.listenForLiveUpdates();
  }
}
