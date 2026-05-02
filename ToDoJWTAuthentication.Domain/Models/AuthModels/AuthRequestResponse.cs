using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoJWTAuthentication.Domain.Models.AuthModels
{
    public class AuthRequestResponse
    {

    }
    public sealed class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
    public sealed class RefreshRequest
    {
        public string RefreshToken { get; set; } = "";
    }
    public sealed class AuthResponse
    {
        public string AccessToken { get; set; } = "";
        public DateTimeOffset AccessTokenExpiresAtUtc { get; set; }

        public string RefreshToken { get; set; } = "";
        public DateTimeOffset RefreshTokenExpiresAtUtc { get; set; }
    }
}
