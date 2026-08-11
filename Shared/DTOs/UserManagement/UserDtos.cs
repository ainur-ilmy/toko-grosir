/* =========================================================================
 * MODULE   : UserDtos
 * DESKRIPSI: DTO manajemen pengguna dan izin hak akses role (PascalCase).
 * ========================================================================= */
using System;

namespace Shared.DTOs.UserManagement
{
    // DTO detail pengguna sistem
    public class UserDto
    {
        public long Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // DTO payload pembuatan pengguna baru
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    // DTO payload pembaruan data pengguna
    public class UpdateUserDto
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO izin hak akses role (Role Permission)
    public class RolePermissionDto
    {
        public long Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public string PermissionKey { get; set; } = string.Empty;
        public bool IsAllowed { get; set; }
    }
}
