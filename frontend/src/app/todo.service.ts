import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface Todo {
  id: number;
  title: string;
  isCompleted: boolean;
}

@Injectable({ providedIn: 'root' })
export class TodoService {
  private http = inject(HttpClient);
  private url = 'http://localhost:5266/api/todos';

  getAll() {
    return this.http.get<Todo[]>(this.url);
  }

  create(title: string) {
    return this.http.post<Todo>(this.url, { title });
  }

  update(todo: Todo) {
    return this.http.put<void>(`${this.url}/${todo.id}`, todo);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
