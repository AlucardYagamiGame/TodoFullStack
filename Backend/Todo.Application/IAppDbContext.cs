using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Todo.Domain;

namespace Todo.Application
{
    public interface IAppDbContext
    {
        DbSet<TodoItem> Todos { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
