import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CareerStore } from './career-store';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  template: `
    <router-outlet />
    <div class="progress" role="status" [class]="store.progress()?.state">
      @if (store.progress(); as progress) {
        <span class="track" aria-hidden="true"></span>
        <span class="text">{{ progress.text }}</span>
      }
    </div>
  `,
  styles: `
    .progress { position: fixed; inset: auto 0 0; background: var(--ink); color: #fff; padding: .7rem var(--gutter); font-size: .9375rem; min-height: 2.75rem; z-index: 5; }
    .track { position: absolute; inset: 0 0 auto; height: 4px; background: var(--sky); transform-origin: left; }
    .working .track { background: var(--suit); width: 30%; animation: travel 1.3s ease-in-out infinite alternate; }
    .failed .track { background: #ff8f8f; }
    @keyframes travel { from { left: 0; } to { left: 70%; } }
    @media (prefers-reduced-motion: reduce) { .working .track { animation: none; width: 60%; } }
  `,
})
export class App {
  protected readonly store = inject(CareerStore);
}
