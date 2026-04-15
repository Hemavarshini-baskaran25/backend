/*import { Routes } from '@angular/router';
import { CreateTicketComponent } from './components/create-ticket/create-ticket';
import { Dashboard } from './components/dashboard/dashboard';

export const routes: Routes = [
  { path: '', component: CreateTicketComponent },
  { path: 'dashboard', component: Dashboard }
];*/
import { Routes } from '@angular/router';
import { CreateTicketComponent } from './components/create-ticket/create-ticket';
import { UserDashboard } from './components/user-dashboard/user-dashboard';

export const routes: Routes = [
  { path: '', redirectTo: 'create-ticket', pathMatch: 'full' },
  { path: 'create-ticket', component: CreateTicketComponent },
  { path: 'dashboard', component: UserDashboard }
];
