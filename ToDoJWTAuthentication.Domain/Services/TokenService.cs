using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ToDoJWTAuthentication.Database.AppDbContextModels;
using ToDoJWTAuthentication.Domain.Models.AuthModels;

namespace ToDoJWTAuthentication.Domain.Services
{
    public sealed class TokenService
    {

        private readonly IConfiguration _config;
        private readonly IRefreshTokenStore _store;
        public TokenService(IConfiguration config, IRefreshTokenStore store)
        {

            _config = config;
            _store = store;

        }
        public async Task<AuthResponse> IssueTokenAsync(int userId, String username, String role, IEnumerable<Claim>? extraClaim = null)
        {
            var now = DateTimeOffset.UtcNow;
            var accessMinutes = int.Parse(_config["Jwt:AccessTokenMinutes"]!);
            var refreshMinutes = int.Parse(_config["Jwt:RefreshTokenMinutes"]!);
            var accessExpires = now.AddMinutes(accessMinutes);
            var refreshExpires = now.AddMinutes(refreshMinutes);
            var accessToken = CreateAccessToken(userId, username, role, accessExpires, extraClaim);

            var refreshToken = GenerateSecureToken();
            var refreshHash = HashToken(refreshToken);

            await _store.SaveAsync(new RefreshToken
            {
                TokenHash = refreshHash,
                Username = username,
                CreatedAtUtc = now,
                ExpiresAtUtc = refreshExpires
            }
            );
            return new AuthResponse
            {
                AccessToken = accessToken,
                AccessTokenExpiresAtUtc = accessExpires,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAtUtc = refreshExpires
            };

        }

        public async Task<AuthResponse?> RefreshAsync(String refreshToken, int userId, string username, string role)
        {
            var refreshHash = HashToken(refreshToken);
            var record = await _store.FindByHashAsync(refreshHash);
            if (record is null) return null;
            if (record.RevokedAtUtc != null) return null;
            if (record.ExpiresAtUtc <= DateTimeOffset.UtcNow) return null;
            if (record.ReplacedByTokenHash != null) return null;
            var now = DateTimeOffset.UtcNow;
            var accessMinutes = int.Parse(_config["Jwt:AccessTokenMinutes"]);
            var refreshMinutes = int.Parse(_config["Jwt:RefreshTokenMinutes"]);

            var accessExpires = now.AddMinutes(accessMinutes);
            var refreshExpires = now.AddMinutes(refreshMinutes);

            var newAccessToken = CreateAccessToken(
                 userId,
                 username,
                 role,
                 accessExpires,
                 null
            );
            var newRefreshToken = GenerateSecureToken();
            var newRefreshHash = HashToken(newRefreshToken);
            await _store.RevokeAsync(refreshHash, newRefreshHash);
            await _store.SaveAsync(new RefreshToken
            {
                TokenHash = newRefreshHash,
                Username = username,
                CreatedAtUtc = now,
                ExpiresAtUtc = refreshExpires
            });
            return new AuthResponse
            {
                AccessToken = newAccessToken,
                AccessTokenExpiresAtUtc = accessExpires,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAtUtc = refreshExpires
            };
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var refreshHash = HashToken(refreshToken);
            var record = await _store.FindByHashAsync(refreshHash);
            if (record is null) return false;
            await _store.RevokeAsync(refreshHash);
            return true;
        }

        public async Task<RefreshToken?> GetTokenRecordAsync(string refreshToken)
        {
            var hash = HashToken(refreshToken);
            return await _store.FindByHashAsync(hash);
        }

        public static string HashToken(string token)
        {
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }

        private static String GenerateSecureToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToHexString(bytes);
        }

        private String CreateAccessToken(int userId, string username, string role, DateTimeOffset accessExpires, IEnumerable<Claim>? extraClaims)
        {
            var issuer = _config["Jwt:Issuer"]!;
            var audience = _config["Jwt:Audience"]!;
            var key = _config["Jwt:Key"]!;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };
            if (extraClaims != null)
            {
                claims.AddRange(extraClaims);
            }
            var token = new JwtSecurityToken
                (
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: accessExpires.UtcDateTime,
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
