import { ApplicationConfig } from '@angular/core';
import { provideRouter, Routes } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { LoginComponent } from './components/login/login.component';
import { GlossaryComponent } from './components/glossary/glossary.component';
import { TermFormComponent } from './components/term-form/term-form.component';

import { authInterceptor } from './services/auth.interceptor';
import { authGuard } from './services/auth.guard';

const routes: Routes = [
  { path: '', redirectTo: 'glossary', pathMatch: 'full' },
  { path: 'glossary', component: GlossaryComponent },
  { path: 'login', component: LoginComponent },
  { path: 'add-term', component: TermFormComponent, canActivate: [authGuard] },
  { path: '**', redirectTo: 'glossary' },
];




export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])),
  ],
};


