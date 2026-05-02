using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoJWTAuthentication.Domain.Models.UserModels
{
    public class UserRequestResponse
    {
    }
    public sealed class UserResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
    }
}
