import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Todo, TodoService } from './todo.service';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  private todoService = inject(TodoService);

  todos = signal<Todo[]>([]);
  newTitle = signal('');
  editingId = signal<number | null>(null);
  editTitle = signal('');
  error = signal('');

  ngOnInit() {
    this.load();
  }

  load() {
    this.todoService.getAll().subscribe({
      next: (todos) => this.todos.set(todos),
      error: () => this.error.set('Сервер недоступний. Перевір, чи запущений бекенд.'),
    });
  }

  add() {
    const title = this.newTitle().trim();
    if (!title) return;

    this.todoService.create(title).subscribe((created) => {
      this.todos.update((list) => [...list, created]);
      this.newTitle.set('');
    });
  }

  toggle(todo: Todo) {
    this.save({ ...todo, isCompleted: !todo.isCompleted });
  }

  startEdit(todo: Todo) {
    this.editingId.set(todo.id);
    this.editTitle.set(todo.title);
  }

  saveEdit(todo: Todo) {
    const title = this.editTitle().trim();
    if (!title) return;

    this.save({ ...todo, title });
    this.editingId.set(null);
  }

  remove(id: number) {
    this.todoService.delete(id).subscribe(() => {
      this.todos.update((list) => list.filter((t) => t.id !== id));
    });
  }

  private save(changed: Todo) {
    this.todoService.update(changed).subscribe(() => {
      this.todos.update((list) => list.map((t) => (t.id === changed.id ? changed : t)));
    });
  }
}
