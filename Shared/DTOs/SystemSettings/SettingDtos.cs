/* =========================================================================
 * MODULE   : SettingDtos
 * DESKRIPSI: DTO Pengaturan Sistem Toko & Konfigurasi Backup (PascalCase).
 * ========================================================================= */
using System;

namespace Shared.DTOs.SystemSettings
{
    // DTO Konfigurasi Setting Toko
    public class SettingDto
    {
        public long Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; }
    }

    // DTO Permintaan Backup Database
    public class BackupRequestDto
    {
        public string FileName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
