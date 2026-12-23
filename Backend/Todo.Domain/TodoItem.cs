using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Domain
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsCompleted { get; set; }
    }
}
