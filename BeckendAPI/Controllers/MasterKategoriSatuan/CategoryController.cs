/* =========================================================================
 * MODULE   : CategoryController
 * DESKRIPSI: Controller API Master Kategori & Sub-Kategori Barang.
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
using Shared.DTOs.MasterKategoriSatuan;

namespace BeckendAPI.Controllers.MasterKategoriSatuan
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/category
        // Mengambil daftar seluruh kategori barang aktif
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<List<CategoryDto>>.Ok(categories));
        }

        // GET: api/category/{id}
        // Mengambil detail kategori berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(long id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (category == null) return NotFound(ApiResponse<object>.Fail("Kategori tidak ditemukan."));

            var dto = new CategoryDto
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };

            return Ok(ApiResponse<CategoryDto>.Ok(dto));
        }

        // POST: api/category
        // Membuat kategori barang baru
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
            {
                return BadRequest(ApiResponse<object>.Fail("Nama kategori wajib diisi."));
            }

            var category = new Category
            {
                Code = dto.Code?.Trim(),
                Name = dto.Name.Trim(),
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            dto.Id = category.Id;
            return Ok(ApiResponse<CategoryDto>.Ok(dto, "Kategori berhasil dibuat."));
        }

        // PUT: api/category/{id}
        // Memperbarui data kategori barang
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(long id, [FromBody] CategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound(ApiResponse<object>.Fail("Kategori tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Code)) category.Code = dto.Code.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Name)) category.Name = dto.Name.Trim();
            if (dto.Description != null) category.Description = dto.Description;
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            dto.Id = category.Id;
            return Ok(ApiResponse<CategoryDto>.Ok(dto, "Kategori berhasil diperbarui."));
        }

        // DELETE: api/category/{id}
        // Menghapus (soft-delete) kategori barang
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(long id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound(ApiResponse<object>.Fail("Kategori tidak ditemukan."));

            category.IsActive = false;
            category.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Kategori berhasil dihapus.", "Sukses"));
        }

        // GET: api/category/{id}/subcategories
        // Mengambil daftar sub-kategori berdasarkan Category ID
        [HttpGet("{id}/subcategories")]
        public async Task<IActionResult> GetSubCategories(long id)
        {
            var subCategories = await _context.SubCategories
                .Where(sc => sc.CategoryId == id && sc.IsActive)
                .OrderBy(sc => sc.Name)
                .Select(sc => new SubCategoryDto
                {
                    Id = sc.Id,
                    CategoryId = sc.CategoryId,
                    CategoryName = sc.Category.Name,
                    Name = sc.Name,
                    Description = sc.Description,
                    IsActive = sc.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<SubCategoryDto>>.Ok(subCategories));
        }

        // POST: api/category/subcategories
        // Membuat sub-kategori barang baru
        [HttpPost("subcategories")]
        public async Task<IActionResult> CreateSubCategory([FromBody] SubCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name) || dto.CategoryId <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("Nama sub-kategori dan CategoryId wajib diisi."));
            }

            var subCategory = new SubCategory
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.SubCategories.Add(subCategory);
            await _context.SaveChangesAsync();

            dto.Id = subCategory.Id;
            return Ok(ApiResponse<SubCategoryDto>.Ok(dto, "Sub-kategori berhasil dibuat."));
        }

        // PUT: api/category/subcategories/{id}
        // Memperbarui sub-kategori
        [HttpPut("subcategories/{id}")]
        public async Task<IActionResult> UpdateSubCategory(long id, [FromBody] SubCategoryDto dto)
        {
            var subCategory = await _context.SubCategories.FindAsync(id);
            if (subCategory == null) return NotFound(ApiResponse<object>.Fail("Sub-kategori tidak ditemukan."));

            if (!string.IsNullOrWhiteSpace(dto.Name)) subCategory.Name = dto.Name.Trim();
            if (dto.Description != null) subCategory.Description = dto.Description;
            subCategory.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            dto.Id = subCategory.Id;
            return Ok(ApiResponse<SubCategoryDto>.Ok(dto, "Sub-kategori berhasil diperbarui."));
        }

        // DELETE: api/category/subcategories/{id}
        // Menghapus sub-kategori
        [HttpDelete("subcategories/{id}")]
        public async Task<IActionResult> DeleteSubCategory(long id)
        {
            var subCategory = await _context.SubCategories.FindAsync(id);
            if (subCategory == null) return NotFound(ApiResponse<object>.Fail("Sub-kategori tidak ditemukan."));

            subCategory.IsActive = false;
            subCategory.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Sub-kategori berhasil dihapus.", "Sukses"));
        }
    }
}
