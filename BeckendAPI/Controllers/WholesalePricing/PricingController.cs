/* =========================================================================
 * MODULE   : PricingController.cs
 * DESKRIPSI: Controller API Manajemen Level Harga & Tier Harga Grosir Produk (snake_case).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Common;
using Shared.DTOs.WholesalePricing;

namespace BeckendAPI.Controllers.WholesalePricing
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PricingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PricingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/pricing/levels
        // Mengambil daftar tingkat harga (ECER, GROSIR, PARTAI)
        [HttpGet("levels")]
        public async Task<IActionResult> GetPriceLevels()
        {
            var levels = await _context.PriceLevels
                .OrderBy(pl => pl.Id)
                .Select(pl => new PriceLevelDto
                {
                    Id = pl.Id,
                    Code = pl.Code,
                    Name = pl.Name,
                    Description = pl.Description
                })
                .ToListAsync();

            return Ok(ApiResponse<List<PriceLevelDto>>.Ok(levels));
        }

        // GET: api/pricing/item/{itemId}
        // Mengambil daftar tier harga grosir untuk suatu produk
        [HttpGet("item/{itemId}")]
        public async Task<IActionResult> GetPricesByItem(long itemId)
        {
            var prices = await _context.ItemPrices
                .Include(p => p.PriceLevel)
                .Where(p => p.ItemUnit.ItemId == itemId && p.IsActive)
                .OrderBy(p => p.PriceLevelId)
                .ThenBy(p => p.MinQty)
                .Select(p => new ItemPriceDto
                {
                    Id = p.Id,
                    ItemUnitId = p.ItemUnitId,
                    PriceLevelId = p.PriceLevelId,
                    PriceLevelName = p.PriceLevel.Name,
                    MinQty = p.MinQty,
                    PurchasePrice = p.PurchasePrice,
                    SellingPrice = p.SellingPrice,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<ItemPriceDto>>.Ok(prices));
        }

        // GET: api/pricing/item-units/{itemUnitId}
        // Mengambil daftar tier harga grosir untuk suatu satuan produk
        [HttpGet("item-units/{itemUnitId}")]
        public async Task<IActionResult> GetPricesByItemUnit(long itemUnitId)
        {
            var prices = await _context.ItemPrices
                .Include(p => p.PriceLevel)
                .Where(p => p.ItemUnitId == itemUnitId && p.IsActive)
                .OrderBy(p => p.PriceLevelId)
                .ThenBy(p => p.MinQty)
                .Select(p => new ItemPriceDto
                {
                    Id = p.Id,
                    ItemUnitId = p.ItemUnitId,
                    PriceLevelId = p.PriceLevelId,
                    PriceLevelName = p.PriceLevel.Name,
                    MinQty = p.MinQty,
                    PurchasePrice = p.PurchasePrice,
                    SellingPrice = p.SellingPrice,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<ItemPriceDto>>.Ok(prices));
        }

        // GET: api/pricing/histories
        // Mengambil log riwayat fluktuasi perubahan harga barang
        [HttpGet("histories")]
        public async Task<IActionResult> GetPriceHistories([FromQuery] long? itemId = null)
        {
            var query = _context.PriceHistories
                .Include(ph => ph.ItemUnit)
                    .ThenInclude(u => u.Item)
                .Include(ph => ph.ItemUnit)
                    .ThenInclude(u => u.Unit)
                .Include(ph => ph.PriceLevel)
                .AsQueryable();

            if (itemId.HasValue && itemId.Value > 0)
            {
                query = query.Where(ph => ph.ItemUnit.ItemId == itemId.Value);
            }

            var list = await query
                .OrderByDescending(ph => ph.ChangedAt)
                .Take(100)
                .Select(ph => new PriceHistoryDto
                {
                    Id = ph.Id,
                    ItemUnitId = ph.ItemUnitId,
                    ItemName = ph.ItemUnit.Item.Name,
                    UnitName = ph.ItemUnit.Unit.Name,
                    PriceLevelName = ph.PriceLevel.Name,
                    OldPurchasePrice = ph.OldPurchasePrice,
                    NewPurchasePrice = ph.NewPurchasePrice,
                    OldSellingPrice = ph.OldSellingPrice,
                    NewSellingPrice = ph.NewSellingPrice,
                    Reason = ph.Reason,
                    ChangedByName = "Kasir/Admin",
                    ChangedAt = ph.ChangedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<List<PriceHistoryDto>>.Ok(list));
        }

        // POST: api/pricing/update
        // Memperbarui harga grosir produk dan merekam log riwayat perubahan harga
        [HttpPost("update")]
        public async Task<IActionResult> UpdateItemPrice([FromBody] UpdateItemPriceDto dto)
        {
            if (dto == null || dto.ItemUnitId <= 0 || dto.PriceLevelId <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("ItemUnitId dan PriceLevelId wajib diisi."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            var existingPrice = await _context.ItemPrices
                .FirstOrDefaultAsync(p => p.ItemUnitId == dto.ItemUnitId && p.PriceLevelId == dto.PriceLevelId && p.MinQty == dto.MinQty);

            decimal oldPurchasePrice = 0m;
            decimal oldSellingPrice = 0m;

            if (existingPrice != null)
            {
                oldPurchasePrice = existingPrice.PurchasePrice;
                oldSellingPrice = existingPrice.SellingPrice;

                existingPrice.PurchasePrice = dto.PurchasePrice;
                existingPrice.SellingPrice = dto.SellingPrice;
                existingPrice.UpdatedBy = userId > 0 ? userId : (long?)null;
                existingPrice.UpdatedAt = DateTime.Now;
            }
            else
            {
                existingPrice = new ItemPrice
                {
                    ItemUnitId = dto.ItemUnitId,
                    PriceLevelId = dto.PriceLevelId,
                    MinQty = dto.MinQty,
                    PurchasePrice = dto.PurchasePrice,
                    SellingPrice = dto.SellingPrice,
                    IsActive = true,
                    UpdatedBy = userId > 0 ? userId : (long?)null,
                    UpdatedAt = DateTime.Now
                };
                _context.ItemPrices.Add(existingPrice);
            }

            // Catat Log Audit Fluktuasi Perubahan Harga
            _context.PriceHistories.Add(new PriceHistory
            {
                ItemUnitId = dto.ItemUnitId,
                PriceLevelId = dto.PriceLevelId,
                OldPurchasePrice = oldPurchasePrice,
                NewPurchasePrice = dto.PurchasePrice,
                OldSellingPrice = oldSellingPrice,
                NewSellingPrice = dto.SellingPrice,
                Reason = dto.Reason ?? "Pembaruan harga grosir",
                ChangedBy = userId > 0 ? userId : (long?)null,
                ChangedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Harga grosir berhasil diperbarui dan dicatat dalam riwayat.", "Sukses"));
        }
    }
}
