/* =========================================================================
 * MODULE   : CustomerController
 * DESKRIPSI: Controller API Master Data Pelanggan Toko.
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
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/customer
        // Mengambil daftar pelanggan terpaginasi
        [HttpGet]
        public async Task<IActionResult> GetCustomers([FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.Customers
                .Include(c => c.PriceLevel)
                .Where(c => c.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.Code.ToLower().Contains(s) ||
                                         c.Name.ToLower().Contains(s) ||
                                         (c.Phone != null && c.Phone.ToLower().Contains(s)));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    Phone = c.Phone,
                    Address = c.Address,
                    PriceLevelId = c.PriceLevelId,
                    PriceLevelName = c.PriceLevel != null ? c.PriceLevel.Name : "ECER",
                    CreditLimit = c.CreditLimit,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                })
                .ToListAsync();

            var result = new PagedResult<CustomerDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(result));
        }

        // GET: api/customer/{id}
        // Mengambil detail pelanggan berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(long id)
        {
            var customer = await _context.Customers
                .Include(c => c.PriceLevel)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (customer == null) return NotFound(ApiResponse<object>.Fail("Pelanggan tidak ditemukan."));

            var dto = new CustomerDto
            {
                Id = customer.Id,
                Code = customer.Code,
                Name = customer.Name,
                Phone = customer.Phone,
                Address = customer.Address,
                PriceLevelId = customer.PriceLevelId,
                PriceLevelName = customer.PriceLevel?.Name ?? "ECER",
                CreditLimit = customer.CreditLimit,
                IsActive = customer.IsActive,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };

            return Ok(ApiResponse<CustomerDto>.Ok(dto));
        }

        // POST: api/customer
        // Menambahkan pelanggan baru
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
            {
                return BadRequest(ApiResponse<object>.Fail("Nama pelanggan wajib diisi."));
            }

            var code = dto.Code?.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                var maxId = await _context.Customers.MaxAsync(c => (long?)c.Id) ?? 0;
                code = $"CS-{(maxId + 1):D4}";
            }

            var existingCode = await _context.Customers.AnyAsync(c => c.Code.ToLower() == code.ToLower());
            if (existingCode)
            {
                return BadRequest(ApiResponse<object>.Fail($"Kode pelanggan '{code}' sudah digunakan. Silakan gunakan kode pelanggan yang berbeda."));
            }

            var customer = new Customer
            {
                Code = code,
                Name = dto.Name.Trim(),
                Phone = dto.Phone,
                Address = dto.Address,
                PriceLevelId = dto.PriceLevelId ?? 1,
                CreditLimit = dto.CreditLimit,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            dto.Id = customer.Id;
            dto.Code = customer.Code;
            return Ok(ApiResponse<CustomerDto>.Ok(dto, "Pelanggan berhasil ditambahkan."));
        }

        // PUT: api/customer/{id}
        // Memperbarui data pelanggan
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(long id, [FromBody] CustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(ApiResponse<object>.Fail("Pelanggan tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Code) && dto.Code.Trim().ToLower() != customer.Code.ToLower())
            {
                var existingCode = await _context.Customers.AnyAsync(c => c.Id != id && c.Code.ToLower() == dto.Code.Trim().ToLower());
                if (existingCode)
                {
                    return BadRequest(ApiResponse<object>.Fail($"Kode pelanggan '{dto.Code}' sudah digunakan oleh pelanggan lain."));
                }
                customer.Code = dto.Code.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.Name)) customer.Name = dto.Name.Trim();
            if (dto.Phone != null) customer.Phone = dto.Phone;
            if (dto.Address != null) customer.Address = dto.Address;
            if (dto.PriceLevelId.HasValue) customer.PriceLevelId = dto.PriceLevelId.Value;
            customer.CreditLimit = dto.CreditLimit;
            customer.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            dto.Id = customer.Id;
            return Ok(ApiResponse<CustomerDto>.Ok(dto, "Pelanggan berhasil diperbarui."));
        }

        // DELETE: api/customer/{id}
        // Menghapus (soft-delete) pelanggan
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(long id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(ApiResponse<object>.Fail("Pelanggan tidak ditemukan."));

            customer.IsActive = false;
            customer.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Pelanggan berhasil dihapus.", "Sukses"));
        }
    }
}
