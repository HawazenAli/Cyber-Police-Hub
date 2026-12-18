import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Victim } from './pages/victim/victim';
import { Investigator } from './pages/investigator/investigator';
import { Admin } from './pages/admin/admin';
import { Analysis } from './pages/analysis/analysis';
import { Chat } from './pages/chat/chat';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'victim', component: Victim },
  { path: 'investigator', component: Investigator },
  { path: 'admin', component: Admin },
  { path: 'analysis', component: Analysis },
  { path: 'chat', component: Chat },
  { path: '**', redirectTo: '' }
];