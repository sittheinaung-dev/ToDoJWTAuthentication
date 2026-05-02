using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoJWTAuthentication.Database.AppDbContextModels;

namespace ToDoJWTAuthentication.Domain
{
    public interface IRefreshTokenStore
    {
        Task SaveAsync(RefreshToken Token);

        Task<RefreshToken?> FindByHashAsync(string tokenHash);

        Task RevokeAsync(string tokenHash, string? replacedByHash = null);
    }
}
