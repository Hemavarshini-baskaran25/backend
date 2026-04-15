import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {}
export interface Ticket {
  id: number;
  description: string;
  category: string;
  priority: string;
  status: string;
}

export interface UserDashboard {
  userId: number;
  userName: string;
  role: string;
  tickets: Ticket[];
}