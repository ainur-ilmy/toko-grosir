/* =========================================================================
 * MODULE   : UserEntities
 * DESKRIPSI: EF Core Entities Pengguna (User), Hak Akses (RolePermission), dan Log Aktivitas (ActivityLog) (snake_case).
 * ========================================================================= */
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Enums;

namespace BeckendAPI.Entities
{
    // Entity Pengguna Sistem / Kasir / Admin
    [Table("users")]
    public class User
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(100), Column("username")]
        public string Username { get; set; }

        [Required, Column("password")]
        public string PasswordHash { get; set; }

        [NotMapped]
        public string Password
        {
            get => PasswordHash;
            set => PasswordHash = value;
        }

        [Required, MaxLength(150), Column("name")]
        public string FullName { get; set; }

        [NotMapped]
        public string Name
        {
            get => FullName;
            set => FullName = value;
        }

        [Column("profile_photo_path")]
        public string ProfilePhotoPath { get; set; }

        [Required, MaxLength(50), Column("role")]
        public UserRole Role { get; set; } = UserRole.Kasir;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Entity Matriks Hak Akses Peran (Role-Permission Matrix)
    [Table("role_permissions")]
    public class RolePermission
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(50), Column("role")]
        public UserRole Role { get; set; }

        [Required, MaxLength(100), Column("permission_key")]
        public string PermissionKey { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Entity Catatan Log Jejak Aktivitas Operasional
    [Table("activity_logs")]
    public class ActivityLog
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("user_id")]
        public long? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        [Required, MaxLength(100), Column("action")]
        public string Action { get; set; }

        [NotMapped]
        public string Activity
        {
            get => Action;
            set => Action = value;
        }

        [Column("description")]
        public string Description { get; set; }

        [MaxLength(45), Column("ip_address")]
        public string IpAddress { get; set; }

        [Column("user_agent")]
        public string UserAgent { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
