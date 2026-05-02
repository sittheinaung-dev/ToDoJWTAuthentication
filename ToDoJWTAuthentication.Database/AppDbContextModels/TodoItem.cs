using System;
using System.Collections.Generic;

namespace ToDoJWTAuthentication.Database.AppDbContextModels;

public partial class TodoItem
{
    public int TodoId { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsDone { get; set; }

    public virtual User User { get; set; } = null!;
}
