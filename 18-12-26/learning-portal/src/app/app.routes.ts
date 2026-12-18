import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Courses } from './courses/courses';
import { CourseDetails } from './course-details/course-details';
import { Dashboard } from './dashboard/dashboard';
import { Profile } from './profile/profile';
import { Progress } from './progress/progress';
import { Login } from './login/login';
import { authGuard } from './auth-guard';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'courses', component: Courses },
  { path: 'courses/:id', component: CourseDetails },
  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'profile', pathMatch: 'full' },
      { path: 'profile', component: Profile },
      { path: 'progress', component: Progress },
    ],
  },
  { path: 'login', component: Login },
  { path: '**', redirectTo: '' },
];