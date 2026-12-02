
import { Routes } from '@angular/router';

import { Login } from './Pages/Login/login';
import { Register } from './Pages/Register/register';
import { Chat } from './Pages/Chat/chat';
import { Posts } from './Pages/post/post';

import { authGuard } from './Services/auth.guard';

export const routes: Routes = [

  {
    path: 'login',
    component: Login
  },

  {
    path: 'register',
    component: Register
  },

  {
    path: 'posts',
    component: Posts,
    canActivate: [authGuard]
  },

  {
    path: 'chat',
    component: Chat,
    canActivate: [authGuard]
  },

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: '**',
    redirectTo: 'login'
  }

];
