import { Component, input } from '@angular/core';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  templateUrl: './empty-state.component.html',
  styleUrl: './empty-state.component.scss',
})
export class EmptyState {
  readonly icon = input<string>('bi-inbox');
  readonly title = input<string>('No records found');
  readonly message = input<string>('');
}
