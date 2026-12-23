using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Todo.Application;
using Todo.Domain;

namespace Todo.Infrastructure
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
    {
        public DbSet<TodoItem> Todos => Set<TodoItem>();  // таблиця Todos
    }
}
