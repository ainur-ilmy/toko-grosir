/* =========================================================================
 * MODULE   : SupplierController
 * DESKRIPSI: Controller API Master Data Pemasok / Supplier.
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
using Shared.DTOs.CustomerSupplier;

namespace BeckendAPI.Controllers.CustomerSupplier
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SupplierController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SupplierController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/supplier
        // Mengambil daftar supplier terpaginasi
        [HttpGet]
        public async Task<IActionResult> GetSuppliers([FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.Suppliers
                .Where(s => s.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchStr = search.Trim().ToLower();
                query = query.Where(s => s.Code.ToLower().Contains(searchStr) ||
                                         s.Name.ToLower().Contains(searchStr) ||
                                         (s.Phone != null && s.Phone.ToLower().Contains(searchStr)));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(s => s.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SupplierDto
                {
                    Id = s.Id,
                    Code = s.Code,
                    Name = s.Name,
                    Phone = s.Phone,
                    Address = s.Address,
                    ContactPerson = s.ContactPerson,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .ToListAsync();

            var result = new PagedResult<SupplierDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<SupplierDto>>.Ok(result));
        }

        // GET: api/supplier/{id}
        // Mengambil detail supplier berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(long id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (supplier == null) return NotFound(ApiResponse<object>.Fail("Supplier tidak ditemukan."));

            var dto = new SupplierDto
            {
                Id = supplier.Id,
                Code = supplier.Code,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Address = supplier.Address,
                ContactPerson = supplier.ContactPerson,
                IsActive = supplier.IsActive,
                CreatedAt = supplier.CreatedAt,
                UpdatedAt = supplier.UpdatedAt
            };

            return Ok(ApiResponse<SupplierDto>.Ok(dto));
        }

        // POST: api/supplier
        // Menambahkan supplier baru
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
            {
                return BadRequest(ApiResponse<object>.Fail("Nama supplier wajib diisi."));
            }

            var code = dto.Code?.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                var maxId = await _context.Suppliers.MaxAsync(s => (long?)s.Id) ?? 0;
                code = $"SUP-{(maxId + 1):D4}";
            }

            var existingCode = await _context.Suppliers.AnyAsync(s => s.Code.ToLower() == code.ToLower());
            if (existingCode)
            {
                return BadRequest(ApiResponse<object>.Fail($"Kode supplier '{code}' sudah digunakan. Silakan gunakan kode supplier yang berbeda."));
            }

            var supplier = new Supplier
            {
                Code = code,
                Name = dto.Name.Trim(),
                Phone = dto.Phone,
                Address = dto.Address,
                ContactPerson = dto.ContactPerson,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            dto.Id = supplier.Id;
            dto.Code = supplier.Code;
            return Ok(ApiResponse<SupplierDto>.Ok(dto, "Supplier berhasil ditambahkan."));
        }

        // PUT: api/supplier/{id}
        // Memperbarui data supplier
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(long id, [FromBody] SupplierDto dto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound(ApiResponse<object>.Fail("Supplier tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Code) && dto.Code.Trim().ToLower() != supplier.Code.ToLower())
            {
                var existingCode = await _context.Suppliers.AnyAsync(s => s.Id != id && s.Code.ToLower() == dto.Code.Trim().ToLower());
                if (existingCode)
                {
                    return BadRequest(ApiResponse<object>.Fail($"Kode supplier '{dto.Code}' sudah digunakan oleh supplier lain."));
                }
                supplier.Code = dto.Code.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.Name)) supplier.Name = dto.Name.Trim();
            if (dto.Phone != null) supplier.Phone = dto.Phone;
            if (dto.Address != null) supplier.Address = dto.Address;
            if (dto.ContactPerson != null) supplier.ContactPerson = dto.ContactPerson;
            supplier.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            dto.Id = supplier.Id;
            return Ok(ApiResponse<SupplierDto>.Ok(dto, "Supplier berhasil diperbarui."));
        }

        // DELETE: api/supplier/{id}
        // Menghapus (soft-delete) supplier
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(long id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound(ApiResponse<object>.Fail("Supplier tidak ditemukan."));

            supplier.IsActive = false;
            supplier.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Supplier berhasil dihapus.", "Sukses"));
        }
    }
}
