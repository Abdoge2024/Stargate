import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Career, NewDuty, Person } from './models';

// The only place that knows the API's addresses and response shapes.
@Injectable({ providedIn: 'root' })
export class ActsApi {
  private readonly http = inject(HttpClient);

  async getPeople(): Promise<Person[]> {
    return (await firstValueFrom(this.http.get<{ people: Person[] }>('/Person'))).people;
  }

  async getPerson(name: string): Promise<Person> {
    const url = `/Person/${encodeURIComponent(name)}`;
    return (await firstValueFrom(this.http.get<{ person: Person }>(url))).person;
  }

  async addPerson(name: string): Promise<Person> {
    return (await firstValueFrom(this.http.post<{ person: Person }>('/Person', { name }))).person;
  }

  async renamePerson(currentName: string, name: string): Promise<Person> {
    const url = `/Person/${encodeURIComponent(currentName)}`;
    return (await firstValueFrom(this.http.put<{ person: Person }>(url, { name }))).person;
  }

  getCareer(name: string): Promise<Career> {
    return firstValueFrom(this.http.get<Career>(`/AstronautDuty/${encodeURIComponent(name)}`));
  }

  async addDuty(duty: NewDuty): Promise<number> {
    return (await firstValueFrom(this.http.post<{ id: number }>('/AstronautDuty', duty))).id;
  }
}

// Turns any failure into one sentence the person using the page can act on.
export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something unexpected happened. Reload the page and try again.';
  }
  if (error.status === 0 || error.status === 502 || error.status === 504) {
    return 'The ACTS API is not responding. Check that it is running, then try again.';
  }
  const body = error.error as { message?: string; errors?: Record<string, string[]> } | null;
  if (body?.message) return body.message;

  const validation = Object.values(body?.errors ?? {}).flat()[0];
  return validation ?? `The API returned an error (${error.status}). Try again in a moment.`;
}
