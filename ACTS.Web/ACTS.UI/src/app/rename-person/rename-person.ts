import { Component, inject, input, linkedSignal, output, signal } from '@angular/core';
import { CareerStore } from '../career-store';

@Component({
  selector: 'app-rename-person',
  template: `
    @if (!editing()) {
      <button type="button" class="quiet" (click)="editing.set(true)">Change name</button>
    } @else {
      <form class="form" (submit)="$event.preventDefault(); save()">
        <div class="field">
          <label for="new-name">New name</label>
          <input id="new-name" autocomplete="off" maxlength="200" [value]="value()" (input)="change($event)"
            [attr.aria-invalid]="!!error()" aria-describedby="rename-error">
        </div>
        <button class="primary" [disabled]="store.busy()">Save name</button>
        <button type="button" class="quiet" (click)="cancel()">Cancel</button>
        <p class="error" id="rename-error" role="alert">{{ error() }}</p>
      </form>
    }
  `,
  styles: `:host { display: block; border-top: 1px solid var(--line); margin-top: 1.25rem; padding-top: 1.25rem; }`,
})
export class RenamePerson {
  protected readonly store = inject(CareerStore);
  readonly name = input.required<string>();
  readonly renamed = output<string>();

  protected readonly editing = signal(false);
  protected readonly value = linkedSignal(() => this.name());
  protected readonly error = signal('');

  protected change(event: Event): void {
    this.value.set((event.target as HTMLInputElement).value);
  }

  protected cancel(): void {
    this.value.set(this.name());
    this.error.set('');
    this.editing.set(false);
  }

  protected async save(): Promise<void> {
    const newName = this.value().trim();
    if (!newName) return this.error.set('Enter a name.');
    if (newName === this.name()) return this.cancel();

    this.error.set('');
    const result = await this.store.renamePerson(this.name(), newName);
    if (result.person) this.renamed.emit(result.person.name);
    else this.error.set(result.error ?? '');
  }
}
