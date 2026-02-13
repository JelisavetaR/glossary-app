import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export enum TermStatus {
  Draft = 0,
  Published = 1,
  Archived = 2
}

export interface GlossaryTerm {
  id: number;
  term: string;
  definition: string;
  status: TermStatus;
  author: string;
}

@Injectable({ providedIn: 'root' })
export class GlossaryService {
  private API_URL = 'http://localhost:5219/api';

  constructor(private http: HttpClient) {}

  private normalizeTerm(raw: any): GlossaryTerm {
    return {
      id: Number(raw?.id ?? raw?.Id),
      term: String(raw?.term ?? raw?.Term ?? ''),
      definition: String(raw?.definition ?? raw?.Definition ?? ''),
      status: Number(raw?.status ?? raw?.Status) as TermStatus,
      author: String(raw?.author ?? raw?.Author ?? ''),
    };
  }

  private normalizeList(arr: any): GlossaryTerm[] {
    if (!Array.isArray(arr)) return [];
    return arr.map(x => this.normalizeTerm(x));
  }

  login(username: string, password: string): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.API_URL}/auth/login`, { username, password });
  }

  getPublishedTerms(): Observable<GlossaryTerm[]> {
    return this.http.get<any[]>(`${this.API_URL}/glossary`).pipe(
      map(arr => this.normalizeList(arr))
    );
  }

  getAllTerms(): Observable<GlossaryTerm[]> {
    return this.http.get<any[]>(`${this.API_URL}/glossary/all`).pipe(
      map(arr => this.normalizeList(arr))
    );
  }

  createTerm(term: string, definition: string): Observable<void> {
    return this.http.post<void>(`${this.API_URL}/glossary`, { term, definition });
  }

  publishTerm(id: number): Observable<any> {
    return this.http.put(`${this.API_URL}/glossary/${id}/publish`, {});
  }

  archiveTerm(id: number): Observable<any> {
    return this.http.put(`${this.API_URL}/glossary/${id}/archive`, {});
  }

  deleteTerm(id: number): Observable<any> {
    return this.http.delete(`${this.API_URL}/glossary/${id}`);
  }
}
