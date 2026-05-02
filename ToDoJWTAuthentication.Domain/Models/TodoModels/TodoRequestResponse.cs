using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoJWTAuthentication.Domain.Models.TodoModels
{
    public class TodoRequestResponse
    {
    }
    public sealed class CreateTodoRequest
    {
        public string Title { get; set; } = "";
    }
    public sealed class UpdateTodoRequest
    {
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }
    }
    public sealed class TodoResponse
    {
        public int TodoId { get; set; }
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }

        public int UserId { get; set; }
    }
}
