import { Injectable, computed, inject, signal } from '@angular/core';
import { ActsApi, errorMessage } from './acts-api';
import { formatDay } from './dates';
import { Career, NewDuty, Person, RETIRED } from './models';

export interface Progress {
  state: 'working' | 'done' | 'failed';
  text: string;
}

// Holds what is on screen, and reports each step while calls are running.
@Injectable({ providedIn: 'root' })
export class CareerStore {
  private readonly api = inject(ActsApi);
  private slowTimer?: ReturnType<typeof setTimeout>;

  readonly people = signal<Person[] | null>(null);
  readonly peopleError = signal<string | null>(null);
  readonly career = signal<Career | null>(null);
  readonly careerError = signal<string | null>(null);
  readonly openName = signal<string | null>(null);
  readonly progress = signal<Progress | null>(null);
  readonly busy = computed(() => this.progress()?.state === 'working');

  async loadPeople(): Promise<void> {
    this.peopleError.set(null);
    this.working('Loading people');
    try {
      const people = await this.api.getPeople();
      this.people.set(people);
      this.done(`${people.length} ${people.length === 1 ? 'person' : 'people'} loaded`);
    } catch (error) {
      this.peopleError.set(errorMessage(error));
      this.failed('People could not be loaded');
    }
  }

  async open(name: string | null): Promise<void> {
    this.openName.set(name);
    this.career.set(null);
    this.careerError.set(null);
    if (!name) return;

    this.working(`Loading duties for ${name}`);
    try {
      const career = await this.api.getCareer(name);
      if (this.openName() !== name) return; // someone else was opened meanwhile
      this.career.set(career);
      const count = career.astronautDuties.length;
      this.done(count === 0
        ? `${name} has no astronaut duties`
        : `${count} ${count === 1 ? 'duty' : 'duties'} loaded for ${name}`);
    } catch (error) {
      if (this.openName() !== name) return;
      this.careerError.set(errorMessage(error));
      this.failed(`Duties for ${name} could not be loaded`);
    }
  }

  async addPerson(name: string): Promise<{ person?: Person; error?: string }> {
    this.working(`Adding ${name}`);
    try {
      const person = await this.api.addPerson(name);
      this.people.update((people) => [...(people ?? []), person]
        .sort((a, b) => a.name.localeCompare(b.name)));
      this.done(`${person.name} added`);
      return { person };
    } catch (error) {
      this.failed(`${name} was not added`);
      return { error: errorMessage(error) };
    }
  }

  async renamePerson(current: string, name: string): Promise<{ person?: Person; error?: string }> {
    this.working(`Renaming ${current}`);
    try {
      const person = await this.api.renamePerson(current, name);
      this.people.update((people) => (people ?? [])
        .map((p) => (p.personId === person.personId ? person : p))
        .sort((a, b) => a.name.localeCompare(b.name)));
      this.done(`${current} is now ${person.name}`);
      return { person };
    } catch (error) {
      this.failed(`${current} was not renamed`);
      return { error: errorMessage(error) };
    }
  }

  async addDuty(duty: NewDuty): Promise<string | null> {
    const previous = this.career()?.astronautDuties.find((d) => !d.dutyEndDate);
    this.working(`Adding ${duty.dutyTitle} for ${duty.name}`);
    let id: number;
    try {
      id = await this.api.addDuty(duty);
    } catch (error) {
      this.failed('The duty was not added');
      return errorMessage(error);
    }

    // The API changes the previous duty and the career dates, so read both again.
    this.working('Duty saved. Updating the timeline');
    try {
      const [career, person] = await Promise.all([
        this.api.getCareer(duty.name), this.api.getPerson(duty.name),
      ]);
      this.people.update((people) =>
        people?.map((p) => (p.personId === person.personId ? person : p)) ?? null);
      if (this.openName() === career.person.name) this.career.set(career);

      const ended = career.astronautDuties.find((d) => d.id === previous?.id);
      const added = career.astronautDuties.find((d) => d.id === id);
      const retired = added?.dutyTitle.toUpperCase() === RETIRED;
      const first = retired ? `${person.name} retired.` : `${added?.dutyTitle ?? 'Duty'} added.`;
      this.done(ended?.dutyEndDate
        ? `${first} ${ended.dutyTitle} now ends ${formatDay(ended.dutyEndDate)}`
        : first);
    } catch {
      this.failed('The duty was saved, but the timeline could not be updated. Reload the page');
    }
    return null;
  }

  private working(text: string): void {
    this.set('working', text);
    this.slowTimer = setTimeout(
      () => this.progress.set({ state: 'working', text: `${text}. The server may be waking up` }), 4000);
  }

  private done(text: string): void { this.set('done', text); }
  private failed(text: string): void { this.set('failed', text); }

  private set(state: Progress['state'], text: string): void {
    clearTimeout(this.slowTimer);
    this.progress.set({ state, text });
  }
}
