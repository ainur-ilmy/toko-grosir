/* =========================================================================
 * MODULE   : UnitController
 * DESKRIPSI: Controller API Master Satuan Kemasan Unit Produk (PCS, PACK, DUS, SLOF).
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Shared.Common;
using Shared.DTOs.MasterKategoriSatuan;

namespace BeckendAPI.Controllers.MasterKategoriSatuan
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UnitController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UnitController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/unit
        // Mengambil daftar satuan unit produk yang aktif
        [HttpGet]
        public async Task<IActionResult> GetUnits()
        {
            var units = await _context.Units
                .Where(u => u.IsActive)
                .OrderBy(u => u.Name)
                .Select(u => new UnitDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<UnitDto>>.Ok(units));
        }

        // GET: api/unit/{id}
        // Mengambil detail satuan unit berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUnitById(long id)
        {
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
            if (unit == null) return NotFound(ApiResponse<object>.Fail("Satuan unit tidak ditemukan."));

            var dto = new UnitDto
            {
                Id = unit.Id,
                Name = unit.Name,
                Description = unit.Description,
                IsActive = unit.IsActive
            };

            return Ok(ApiResponse<UnitDto>.Ok(dto));
        }

        // POST: api/unit
        // Menambahkan satuan unit baru
        [HttpPost]
        public async Task<IActionResult> CreateUnit([FromBody] UnitDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
            {
                return BadRequest(ApiResponse<object>.Fail("Nama satuan unit wajib diisi."));
            }

            var unit = new Unit
            {
                Name = dto.Name.Trim().ToUpper(),
                Description = dto.Description,
                IsActive = true
            };

            _context.Units.Add(unit);
            await _context.SaveChangesAsync();

            dto.Id = unit.Id;
            return Ok(ApiResponse<UnitDto>.Ok(dto, "Satuan unit berhasil ditambahkan."));
        }

        // PUT: api/unit/{id}
        // Memperbarui data satuan unit
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUnit(long id, [FromBody] UnitDto dto)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null) return NotFound(ApiResponse<object>.Fail("Satuan unit tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Name)) unit.Name = dto.Name.Trim().ToUpper();
            if (dto.Description != null) unit.Description = dto.Description;

            await _context.SaveChangesAsync();

            dto.Id = unit.Id;
            return Ok(ApiResponse<UnitDto>.Ok(dto, "Satuan unit berhasil diperbarui."));
        }

        // DELETE: api/unit/{id}
        // Menghapus satuan unit
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUnit(long id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null) return NotFound(ApiResponse<object>.Fail("Satuan unit tidak ditemukan."));

            unit.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Satuan unit berhasil dihapus.", "Sukses"));
        }
    }
}
