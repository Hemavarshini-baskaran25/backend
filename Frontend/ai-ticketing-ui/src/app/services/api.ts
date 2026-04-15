import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  private baseUrl = 'https://localhost:7082';

  constructor(private http: HttpClient) {}

  login(data: any) {
    return this.http.post(`${this.baseUrl}/api/User/login`, data);
  }

  createTicket(userId: number, data: any) {
    return this.http.post(
      `${this.baseUrl}/api/Ticket?userId=${userId}`,
      data
    );
  }

  getDashboard(userId: number) {
    return this.http.get(
      `${this.baseUrl}/api/User/dashboard?userId=${userId}`
    );
  }

  getAllTickets() {
    return this.http.get(`${this.baseUrl}/api/Admin/tickets`);
  }
  getUserTickets(userId: number) {
  return this.http.get<any>(`https://localhost:7082/api/User/dashboard?userId=${userId}`);
}
}