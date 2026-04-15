import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-user-dashboard',
  standalone: true,
  imports: [CommonModule],   // ✅ ADD THIS LINE
  templateUrl: './user-dashboard.html'
})
export class UserDashboard implements OnInit {

  tickets: any[] = [];
  userId = 3; // 🔥 use same id you used before

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.loadTickets();
  }

  loadTickets() {
    this.api.getUserTickets(this.userId).subscribe({
      next: (res) => {
        console.log(res);
        this.tickets = res.tickets;
      },
      error: (err) => {
        console.log(err);
      }
    });
  }
}