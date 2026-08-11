/* =========================================================================
 * MODULE   : AuthDtos
 * DESKRIPSI: DTO autentikasi login, profil pengguna, dan audit trail aktivitas (PascalCase).
 * ========================================================================= */
using System;

namespace Shared.DTOs.Auth
{
    // DTO payload permintaan login pengguna
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // DTO payload respon login berhasil yang berisi token JWT / Sanctum & data user
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserProfileDto User { get; set; }
    }

    // DTO profil pengguna aktif
    public class UserProfileDto
    {
        public long Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string ProfilePhotoUrl { get; set; }
    }

    // DTO log aktivitas audit trail pengguna
    public class ActivityLogDto
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public string Username { get; set; }
        public string Activity { get; set; } = string.Empty;
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
