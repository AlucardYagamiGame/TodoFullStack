using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Domain;

namespace Todo.Application.Features;

// QUERY: прочитати всі
public record GetTodosQuery : IRequest<List<TodoItem>>;

public class GetTodosHandler(IAppDbContext db) : IRequestHandler<GetTodosQuery, List<TodoItem>>
{
    public Task<List<TodoItem>> Handle(GetTodosQuery query, CancellationToken ct) =>
        db.Todos.AsNoTracking().ToListAsync(ct);
}

// COMMAND: створити
public record CreateTodoCommand([Required] string Title) : IRequest<TodoItem>;

public class CreateTodoHandler(IAppDbContext db) : IRequestHandler<CreateTodoCommand, TodoItem>
{
    public async Task<TodoItem> Handle(CreateTodoCommand command, CancellationToken ct)
    {
        var item = new TodoItem { Title = command.Title };
        db.Todos.Add(item);
        await db.SaveChangesAsync(ct);   // тут EF Core робить INSERT
        return item;
    }
}

// COMMAND: змінити
public record UpdateTodoCommand(int Id, [Required] string Title, bool IsCompleted) : IRequest<bool>;

public class UpdateTodoHandler(IAppDbContext db) : IRequestHandler<UpdateTodoCommand, bool>
{
    public async Task<bool> Handle(UpdateTodoCommand command, CancellationToken ct)
    {
        var item = await db.Todos.FindAsync([command.Id], ct);
        if (item is null) return false;

        item.Title = command.Title;
        item.IsCompleted = command.IsCompleted;
        await db.SaveChangesAsync(ct);   // UPDATE
        return true;
    }
}

// COMMAND: видалити
public record DeleteTodoCommand(int Id) : IRequest<bool>;

public class DeleteTodoHandler(IAppDbContext db) : IRequestHandler<DeleteTodoCommand, bool>
{
    public async Task<bool> Handle(DeleteTodoCommand command, CancellationToken ct)
    {
        var item = await db.Todos.FindAsync([command.Id], ct);
        if (item is null) return false;

        db.Todos.Remove(item);
        await db.SaveChangesAsync(ct);   // DELETE
        return true;
    }
}
