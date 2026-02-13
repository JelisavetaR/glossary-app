import { Component } from '@angular/core';
import { GlossaryService } from '../../services/glossary.service';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-term-form',
  standalone: true,
  imports: [CommonModule ,FormsModule],
  templateUrl: './term-form.component.html',
  styleUrls: ['./term-form.component.css']
})
export class TermFormComponent {
  term = '';
  definition = '';
  error = '';

  constructor(private service: GlossaryService, private router: Router) { }

  create() {
    this.error = '';

    if (!this.term.trim() || !this.definition.trim()) {
      this.error = 'Term and definition are required.';
      return;
    }

    this.service.createTerm(this.term, this.definition).subscribe({
      next: () => this.router.navigate(['/glossary']),

      //error: (err) => this.error = err.error?.message ?? 'Error creating term'
      error: (err: any) => this.error = err?.error?.message ?? 'Create failed'

    });
  }

}
