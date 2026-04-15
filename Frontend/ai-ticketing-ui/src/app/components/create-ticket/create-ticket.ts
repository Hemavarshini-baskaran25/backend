/*import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-create-ticket',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './create-ticket.html'
})
export class CreateTicketComponent {

  description = '';
  category = '';

  constructor(private api: ApiService) {}

 submit() {
  const userId = 3; // hardcode for now

  console.log("Calling API...");

  this.api.createTicket({
    description: this.description,
    category: this.category
  }, userId).subscribe({
    next: (res) => {
      console.log("SUCCESS", res);
      alert("Ticket Created Successfully!");
    },
    error: (err) => {
      console.log("ERROR", err);
      alert("Error creating ticket");
    }
  });
}
tickets: any[] = [];

loadTickets() {
  this.api.getUserTickets(3).subscribe(res => {
    this.tickets = res.tickets;
  });
}
}*/
import { Component } from '@angular/core';
import { ApiService } from '../../services/api';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-create-ticket',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './create-ticket.html'
})
export class CreateTicketComponent {

  description = '';
  category = '';

  constructor(private api: ApiService) {}

  submit() {

    const userId = 3; // TEMP (we will improve later)

    this.api.createTicket(userId, {
      description: this.description,
      category: this.category
    }).subscribe({
      next: (res: any) => {
        console.log('SUCCESS:', res);
        alert('Ticket Created!');
      },
      error: (err) => {
        console.log(err);
        alert('Error creating ticket');
      }
    });
  }
}