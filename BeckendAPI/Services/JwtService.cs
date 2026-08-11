/* =========================================================================
 * MODULE   : JwtService
 * DESKRIPSI: Service pencipta dan verifikator JWT Token untuk autentikasi API.
 * ========================================================================= */
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BeckendAPI.Entities;

namespace BeckendAPI.Services
{
    public class JwtService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        // Menerbitkan JWT Token baru saat user berhasil login
        public string GenerateToken(User user)
        {
            var secretKey = _config["JwtSettings:SecretKey"] ?? "TokoGrosirSuperSecureSecretJwtKey2026!#MegaCrypticKeyForTokenSignature";
            var issuer = _config["JwtSettings:Issuer"] ?? "TokoGrosirWebApi";
            var audience = _config["JwtSettings:Audience"] ?? "TokoGrosirClients";
            var expiryHours = int.TryParse(_config["JwtSettings:ExpiryInHours"], out var h) ? h : 24;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("FullName", user.Name ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role.ToString().ToUpper())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(expiryHours),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
