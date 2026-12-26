import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { AddDuty } from '../add-duty/add-duty';
import { AddPerson } from '../add-person/add-person';
import { CareerStore } from '../career-store';
import { formatDay, today } from '../dates';
import { RenamePerson } from '../rename-person/rename-person';
import { AstronautDuty, Person, PersonStatus, RETIRED, statusOf } from '../models';
import { TimeAxis } from '../time-axis';

type Filter = 'all' | PersonStatus;

@Component({
  selector: 'app-roster',
  imports: [AddDuty, AddPerson, RenamePerson],
  templateUrl: './roster.html',
  styleUrl: './roster.css',
})
export class Roster {
  protected readonly store = inject(CareerStore);
  private readonly router = inject(Router);

  // Comes from the address, for example /?person=David%20Chen, so a career can be linked to
  readonly person = input<string>();

  protected readonly search = signal('');
  protected readonly filter = signal<Filter>('all');
  protected readonly adding = signal(false);
  protected readonly statusOf = statusOf;
  protected readonly formatDay = formatDay;
  private readonly today = today();

  protected readonly filters = computed(() => {
    const people = this.store.people() ?? [];
    const count = (status: PersonStatus) => people.filter((p) => statusOf(p) === status).length;
    return [
      { key: 'all' as Filter, label: 'Everyone', count: people.length },
      { key: 'active' as Filter, label: 'Active', count: count('active') },
      { key: 'retired' as Filter, label: 'Retired', count: count('retired') },
      { key: 'none' as Filter, label: 'Not assigned', count: count('none') },
    ];
  });

  protected readonly visible = computed(() => {
    const text = this.search().trim().toLowerCase();
    const filter = this.filter();
    return (this.store.people() ?? []).filter((p) =>
      p.name.toLowerCase().includes(text) && (filter === 'all' || statusOf(p) === filter));
  });

  protected readonly openIsVisible = computed(() =>
    this.visible().some((p) => p.name === this.store.openName()));

  protected readonly axis = computed(() => {
    const dates = (this.store.people() ?? [])
      .flatMap((p) => [p.careerStartDate, p.careerEndDate])
      .concat((this.store.career()?.astronautDuties ?? []).map((d) => d.dutyStartDate))
      .filter((d): d is string => !!d);
    return new TimeAxis(dates, this.today);
  });

  constructor() {
    untracked(() => this.start());
    effect(() => {
      const name = this.person() ?? null;
      if (this.store.people()) untracked(() => this.openIfNew(name));
    });
  }

  protected async start(): Promise<void> {
    await this.store.loadPeople();
  }

  protected toggle(person: Person): void {
    this.go(this.store.openName() === person.name ? null : person.name);
  }

  protected retry(): void {
    void this.store.open(this.store.openName());
  }

  protected closeAdd(name: string | null): void {
    this.adding.set(false);
    if (!name) return;
    this.search.set('');
    this.filter.set('all');
    this.go(name);
  }

  protected showRenamed(name: string): void {
    this.search.set('');
    this.go(name);
  }

  protected text(event: Event): string {
    return (event.target as HTMLInputElement).value;
  }

  protected summary(person: Person): string {
    switch (statusOf(person)) {
      case 'none': return 'No astronaut duties';
      case 'retired': return `${person.currentRank}, retired`;
      default: return `${person.currentRank}, ${person.currentDutyTitle}`;
    }
  }

  protected careerDates(person: Person): string {
    return this.range(person.careerStartDate!, person.careerEndDate);
  }

  protected dutyDates(duty: AstronautDuty): string {
    return this.isRetirement(duty)
      ? `From ${formatDay(duty.dutyStartDate)}`
      : this.range(duty.dutyStartDate, duty.dutyEndDate);
  }

  protected isRetirement(duty: AstronautDuty): boolean {
    return duty.dutyTitle.toUpperCase() === RETIRED;
  }

  private range(from: string, to: string | null): string {
    return to ? `${formatDay(from)} to ${formatDay(to)}` : `${formatDay(from)} to today`;
  }

  private openIfNew(name: string | null): void {
    // Matches the API, which ignores capital letters in names
    const match = this.store.people()?.find((p) => p.name.toLowerCase() === name?.toLowerCase());
    const target = match?.name ?? name;
    if (target !== this.store.openName()) void this.store.open(target);
  }

  private go(name: string | null): void {
    void this.router.navigate([], { queryParams: { person: name } });
  }
}
