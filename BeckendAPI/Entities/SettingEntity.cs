/* =========================================================================
 * MODULE   : SettingEntity
 * DESKRIPSI: EF Core Entity Pengaturan Konfigurasi Sistem Toko (Setting).
 * ========================================================================= */
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeckendAPI.Entities
{
    // Entity Pengaturan Konfigurasi Sistem Toko
    [Table("Settings")]
    public class Setting
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(150)]
        public string Key { get; set; }

        public string Value { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
