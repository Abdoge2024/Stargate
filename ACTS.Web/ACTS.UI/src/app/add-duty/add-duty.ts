import { Component, computed, inject, input, linkedSignal, signal } from '@angular/core';
import { CareerStore } from '../career-store';
import { addDays, formatDay, toTime } from '../dates';
import { Career, RETIRED } from '../models';

@Component({
  selector: 'app-add-duty',
  template: `
    @if (retired()) {
      <p class="note">{{ career().person.name }} is retired, so no more duties can be added.</p>
    } @else {
      <form class="form" (submit)="$event.preventDefault(); save()">
        @if (current()) {
          <fieldset class="choice">
            <legend>What happens next</legend>
            <label><input type="radio" name="kind" [checked]="!retiring()" (change)="retiring.set(false)"> New duty</label>
            <label><input type="radio" name="kind" [checked]="retiring()" (change)="retiring.set(true)"> Retirement</label>
          </fieldset>
        }
        @if (!retiring()) {
          <div class="field">
            <label for="duty-title">Duty title</label>
            <input id="duty-title" autocomplete="off" maxlength="100" list="titles" [value]="title()" (input)="title.set(value($event))">
            <datalist id="titles">
              <option>Pilot</option><option>Commander</option><option>Mission Specialist</option>
              <option>Flight Engineer</option><option>Payload Specialist</option>
            </datalist>
          </div>
        }
        <div class="field short">
          <label for="duty-rank">Rank</label>
          <input id="duty-rank" autocomplete="off" maxlength="50" [value]="rank()" (input)="rank.set(value($event))">
        </div>
        <div class="field short">
          <label for="duty-start">{{ retiring() ? 'Retires on' : 'Starts on' }}</label>
          <input id="duty-start" type="date" [min]="earliest()" [value]="start()" (input)="start.set(value($event))">
        </div>
        <button class="primary" [disabled]="store.busy()">{{ retiring() ? 'Retire' : 'Add duty' }}</button>
        <p class="note">{{ effect() }}</p>
        <p class="error" role="alert">{{ error() }}</p>
      </form>
    }
  `,
})
export class AddDuty {
  protected readonly store = inject(CareerStore);
  readonly career = input.required<Career>();

  protected readonly current = computed(() => this.career().astronautDuties.find((d) => !d.dutyEndDate));
  protected readonly retired = computed(() => this.current()?.dutyTitle.toUpperCase() === RETIRED);
  protected readonly earliest = computed(() => {
    const duty = this.current();
    return duty ? addDays(duty.dutyStartDate, 1) : null;
  });

  // The form starts again whenever the career changes
  protected readonly retiring = linkedSignal({ source: this.career, computation: () => false });
  protected readonly title = linkedSignal({ source: this.career, computation: () => '' });
  protected readonly rank = linkedSignal(() => this.current()?.rank ?? '');
  protected readonly start = linkedSignal({ source: this.career, computation: () => '' });
  protected readonly error = signal('');

  // Shows what the rules will do before anything is saved
  protected readonly effect = computed(() => {
    const duty = this.current();
    if (!duty) return 'This will be the first duty, so it also starts the career.';
    if (!this.start() || this.tooEarly()) {
      return `Must start after ${formatDay(duty.dutyStartDate)}, when ${duty.dutyTitle} began.`;
    }
    const lastDay = formatDay(addDays(this.start(), -1));
    return this.retiring()
      ? `${duty.dutyTitle} and the career will both end ${lastDay}.`
      : `${duty.dutyTitle} will end ${lastDay}.`;
  });

  protected value(event: Event): string {
    return (event.target as HTMLInputElement).value;
  }

  protected async save(): Promise<void> {
    const dutyTitle = this.retiring() ? RETIRED : this.title().trim();
    const rank = this.rank().trim();
    if (!dutyTitle) return this.error.set('Enter a duty title.');
    if (!rank) return this.error.set('Enter a rank.');
    if (!this.start()) return this.error.set('Choose a start date.');
    if (this.tooEarly()) return this.error.set('Choose a later start date.');

    this.error.set('');
    const error = await this.store.addDuty({
      name: this.career().person.name, rank, dutyTitle, dutyStartDate: this.start(),
    });
    this.error.set(error ?? '');
  }

  private tooEarly(): boolean {
    const earliest = this.earliest();
    return !!earliest && !!this.start() && toTime(this.start()) < toTime(earliest);
  }

}
