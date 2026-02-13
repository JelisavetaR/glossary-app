import { Component, ChangeDetectorRef } from '@angular/core';
import { GlossaryService } from '../../services/glossary.service';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  username = '';
  password = '';
  error = '';

  constructor(
    private service: GlossaryService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  login() {
    this.error = '';

    if (!this.username.trim() || !this.password.trim()) {
      this.error = 'Molimo unesite korisničko ime i lozinku.';
      this.cdr.detectChanges();
      return;
    }

    this.service.login(this.username.trim(), this.password.trim()).subscribe({
      next: (res) => {
        if (res?.token) {
          localStorage.setItem('token', res.token);
          this.router.navigate(['/glossary']);
        } else {
          this.error = 'Login nije uspeo (token nije vraćen).';
          this.cdr.detectChanges();
        }
      },
      error: (err: any) => {
        console.error('Detalji greške sa servera:', err);


        const msg =
          err?.error?.message ||
          err?.error ||
          (err?.status === 401 ? 'Pogrešno korisničko ime ili lozinka.' : null) ||
          'Došlo je do neočekivane greške.';

        this.error = typeof msg === 'string' ? msg : 'Pogrešno korisničko ime ili lozinka.';
        this.cdr.detectChanges();
      }
    });
  }
}
