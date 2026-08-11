/* =========================================================================
 * MODULE   : UserController
 * DESKRIPSI: Controller API Manajemen Pengguna (User Staff Accounts & Role Permissions).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Shared.Common;
using Shared.DTOs.UserManagement;
using Shared.Enums;

namespace BeckendAPI.Controllers.UserManagement
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/user
        // Mengambil daftar pengguna sistem
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.Username)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Name = u.Name,
                    Role = u.Role.ToString().ToUpper(),
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<List<UserDto>>.Ok(users));
        }

        // GET: api/user/{id}
        // Mengambil detail pengguna berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.IsActive);

            if (user == null) return NotFound(ApiResponse<object>.Fail("Pengguna tidak ditemukan."));

            var dto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Role = user.Role.ToString().ToUpper(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            return Ok(ApiResponse<UserDto>.Ok(dto));
        }

        // POST: api/user
        // Menambahkan pengguna baru (Staff Account)
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Username) || string.IsNullOrWhiteSpace(dto?.Password))
            {
                return BadRequest(ApiResponse<object>.Fail("Username dan password wajib diisi."));
            }

            var exists = await _context.Users.AnyAsync(u => u.Username == dto.Username.Trim());
            if (exists)
            {
                return BadRequest(ApiResponse<object>.Fail($"Username '{dto.Username}' sudah digunakan."));
            }

            Enum.TryParse<UserRole>(dto.Role, true, out var roleEnum);

            var user = new User
            {
                Username = dto.Username.Trim(),
                Name = dto.Name?.Trim() ?? dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = roleEnum != 0 ? roleEnum : UserRole.Kasir,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var responseDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Role = user.Role.ToString().ToUpper(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            return Ok(ApiResponse<UserDto>.Ok(responseDto, "Pengguna baru berhasil ditambahkan."));
        }

        // PUT: api/user/{id}
        // Memperbarui data pengguna
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(long id, [FromBody] UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(ApiResponse<object>.Fail("Pengguna tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Name)) user.Name = dto.Name.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Password)) user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            if (!string.IsNullOrWhiteSpace(dto.Role) && Enum.TryParse<UserRole>(dto.Role, true, out var roleEnum))
            {
                user.Role = roleEnum;
            }
            user.IsActive = dto.IsActive;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var responseDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Role = user.Role.ToString().ToUpper(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            return Ok(ApiResponse<UserDto>.Ok(responseDto, "Pengguna berhasil diperbarui."));
        }

        // DELETE: api/user/{id}
        // Menghapus (soft-delete) pengguna
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(ApiResponse<object>.Fail("Pengguna tidak ditemukan."));

            user.IsActive = false;
            user.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Pengguna berhasil dihapus.", "Sukses"));
        }
    }
}
