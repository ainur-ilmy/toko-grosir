/* =========================================================================
 * MODULE   : SettingController
 * DESKRIPSI: Controller API Konfigurasi Pengaturan Sistem Toko.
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
using Shared.DTOs.SystemSettings;

namespace BeckendAPI.Controllers.SystemSettings
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SettingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SettingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/setting
        // Mengambil daftar pengaturan toko
        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            var list = await _context.Settings
                .OrderBy(s => s.Key)
                .Select(s => new SettingDto
                {
                    Id = s.Id,
                    Key = s.Key,
                    Value = s.Value
                })
                .ToListAsync();

            return Ok(ApiResponse<List<SettingDto>>.Ok(list));
        }

        // POST: api/setting
        // Memperbarui pengaturan toko berdasarkan Key
        [HttpPost]
        public async Task<IActionResult> UpdateSetting([FromBody] SettingDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Key))
            {
                return BadRequest(ApiResponse<object>.Fail("Key pengaturan wajib diisi."));
            }

            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == dto.Key);
            if (setting != null)
            {
                setting.Value = dto.Value;
                setting.UpdatedAt = DateTime.Now;
            }
            else
            {
                setting = new Setting
                {
                    Key = dto.Key.Trim(),
                    Value = dto.Value,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Settings.Add(setting);
            }

            await _context.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("Pengaturan toko berhasil disimpan.", "Sukses"));
        }
    }
}
