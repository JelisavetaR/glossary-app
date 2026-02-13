import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

import { GlossaryService, GlossaryTerm, TermStatus } from '../../services/glossary.service';
import { AuthService } from '../../services/auth.services';



@Component({
  selector: 'app-glossary',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './glossary.component.html',
  styleUrls: ['./glossary.component.css'],
})
export class GlossaryComponent implements OnInit {
  terms: GlossaryTerm[] = [];
  TermStatus = TermStatus;

 constructor(
    private service: GlossaryService,
    public auth: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadTerms();
  }

  loadTerms(): void {
    const source$ = this.auth.isAuthenticated()
      ? this.service.getAllTerms()
      : this.service.getPublishedTerms();

    source$.subscribe({
      next: (data) => {
        this.terms = data;
        //console.log('TERMS FROM API (normalized):', this.terms);

        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Load terms error:', err);
        this.terms = [];
        this.cdr.detectChanges();
      }
    });
  }

  publish(id: number) {
    this.service.publishTerm(id).subscribe({
      next: () => this.loadTerms(),
      error: (err: any) => alert(err?.error?.message ?? 'Publish failed')
    });
  }

  archive(id: number) {
    this.service.archiveTerm(id).subscribe({
      next: () => this.loadTerms(),
      error: (err: any) => alert(err?.error?.message ?? 'Archive failed')
    });
  }

  delete(term: GlossaryTerm) {
    if (!confirm('Delete this draft term?')) return;

    this.service.deleteTerm(term.id).subscribe({
      next: () => this.loadTerms(),
      error: (err: any) => alert(err?.error?.message ?? 'Delete failed')
    });
  }

  canDelete(term: GlossaryTerm): boolean {
    return this.auth.isAuthenticated()
      && term.status === TermStatus.Draft
      && term.author === this.auth.getUsername();
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
