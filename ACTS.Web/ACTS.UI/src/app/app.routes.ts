import { Routes } from '@angular/router';
import { Roster } from './roster/roster';

export const routes: Routes = [
  { path: '', component: Roster },
  { path: '**', redirectTo: '' },
];
