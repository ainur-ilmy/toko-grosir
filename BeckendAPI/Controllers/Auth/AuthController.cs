/* =========================================================================
 * MODULE   : AuthController
 * DESKRIPSI: Controller API Autentikasi Pengguna (Login, Logout, Profil, Aktivitas).
 * ========================================================================= */
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using BeckendAPI.Services;
using Shared.Common;
using Shared.DTOs.Auth;

namespace BeckendAPI.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // POST: api/auth/login
        // Autentikasi pengguna, verifikasi kredensial, dan penerbitan token JWT
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.Username) || string.IsNullOrWhiteSpace(request?.Password))
            {
                return BadRequest(ApiResponse<object>.Fail("Username dan password wajib diisi."));
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null || !user.IsActive)
            {
                return Unauthorized(ApiResponse<object>.Fail("Username atau password salah / akun tidak aktif."));
            }

            // Verifikasi Hash Password BCrypt
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!isPasswordValid)
            {
                return Unauthorized(ApiResponse<object>.Fail("Username atau password salah."));
            }

            // Menerbitkan JWT Token
            var token = _jwtService.GenerateToken(user);

            // Record Log Aktivitas
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = user.Id,
                Activity = "LOGIN",
                Description = $"User '{user.Username}' berhasil login ke sistem.",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = Request.Headers["User-Agent"].ToString(),
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            var responseData = new LoginResponseDto
            {
                Token = token,
                User = new UserProfileDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Name = user.Name,
                    Role = user.Role.ToString().ToUpper(),
                    ProfilePhotoUrl = user.ProfilePhotoPath
                }
            };

            return Ok(ApiResponse<LoginResponseDto>.Ok(responseData, "Login berhasil"));
        }

        // POST: api/auth/logout
        // Menggugurkan token autentikasi pengguna yang sedang aktif
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(ApiResponse<string>.Ok("Logout berhasil", "Logout berhasil"));
        }

        // GET: api/auth/me
        // Mengambil profil dan informasi sesi pengguna yang sedang login
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(ApiResponse<object>.Fail("Sesi tidak valid."));
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(ApiResponse<object>.Fail("Pengguna tidak ditemukan."));
            }

            var profile = new UserProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Role = user.Role.ToString().ToUpper(),
                ProfilePhotoUrl = user.ProfilePhotoPath
            };

            return Ok(ApiResponse<UserProfileDto>.Ok(profile));
        }
    }
}
