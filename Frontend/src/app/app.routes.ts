import { Routes } from '@angular/router';
import { Login } from './Pages/Login/login';
import { Register } from './Pages/Register/register';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: '', redirectTo: 'login', pathMatch: 'full' }
];