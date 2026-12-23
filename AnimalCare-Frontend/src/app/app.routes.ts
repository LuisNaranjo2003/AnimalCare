
import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';

export const routes: Routes = [
  {
    path: 'login',
    component: Login,
    title: 'Iniciar Sesión | AnimalCare'
  },
  {
    path: 'register',
    component: Register,
    title: 'Crear Cuenta | AnimalCare'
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
