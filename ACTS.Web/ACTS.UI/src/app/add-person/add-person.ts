import { Component, ElementRef, inject, output, signal, viewChild, afterNextRender } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { CareerStore } from '../career-store';

@Component({
  selector: 'app-add-person',
  imports: [ReactiveFormsModule],
  template: `
    <form class="form" (submit)="$event.preventDefault(); save()">
      <div class="field">
        <label for="person-name">Full name</label>
        <input #input id="person-name" autocomplete="off" maxlength="200" [formControl]="name"
          [attr.aria-invalid]="!!error()" aria-describedby="person-error">
      </div>
      <button class="primary" [disabled]="store.busy()">Add person</button>
      <button type="button" class="quiet" (click)="closed.emit(null)">Cancel</button>
      <p class="error" id="person-error" role="alert">{{ error() }}</p>
    </form>
  `,
})
export class AddPerson {
  protected readonly store = inject(CareerStore);
  protected readonly name = new FormControl('', { nonNullable: true, validators: Validators.required });
  protected readonly error = signal('');
  readonly closed = output<string | null>();
  private readonly input = viewChild.required<ElementRef<HTMLInputElement>>('input');

  constructor() {
    afterNextRender(() => this.input().nativeElement.focus());
  }

  protected async save(): Promise<void> {
    const name = this.name.value.trim();
    if (!name) {
      this.error.set('Enter a name.');
      return;
    }
    this.error.set('');
    const result = await this.store.addPerson(name);
    if (result.person) this.closed.emit(result.person.name);
    else this.error.set(result.error ?? '');
  }
}
