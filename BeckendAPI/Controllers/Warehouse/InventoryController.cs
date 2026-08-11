/* =========================================================================
 * MODULE   : InventoryController
 * DESKRIPSI: Controller API Stok Gudang, Lokasi Rak, Mutasi Kartu Stok, dan Opname Stock Adjustment.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Shared.Common;
using Shared.DTOs.Warehouse;
using Shared.Enums;

namespace BeckendAPI.Controllers.Warehouse
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/inventory/locations
        // Mengambil daftar lokasi gudang / toko yang aktif
        [HttpGet("locations")]
        public async Task<IActionResult> GetStockLocations()
        {
            var locations = await _context.StockLocations
                .Where(sl => sl.IsActive)
                .OrderBy(sl => sl.Id)
                .Select(sl => new StockLocationDto
                {
                    Id = sl.Id,
                    Code = sl.Code,
                    Name = sl.Name,
                    Description = sl.Description,
                    IsActive = sl.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<StockLocationDto>>.Ok(locations));
        }

        // GET: api/inventory/stocks
        // Mengambil total stok fisik terpaginasi (selalu dicatat dalam Base Unit)
        [HttpGet("stocks")]
        public async Task<IActionResult> GetInventoryStocks([FromQuery] long? stockLocationId, [FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.Inventories
                .Include(inv => inv.Item)
                    .ThenInclude(i => i.ItemUnits)
                        .ThenInclude(u => u.Unit)
                .Include(inv => inv.StockLocation)
                .AsQueryable();

            if (stockLocationId.HasValue)
            {
                query = query.Where(inv => inv.StockLocationId == stockLocationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(inv => inv.Item.Code.ToLower().Contains(s) || inv.Item.Name.ToLower().Contains(s));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(inv => inv.Item.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(inv => new InventoryStockDto
                {
                    Id = inv.Id,
                    ItemId = inv.ItemId,
                    ItemCode = inv.Item.Code,
                    ItemName = inv.Item.Name,
                    BaseUnitName = inv.Item.ItemUnits.Where(u => u.IsBaseUnit).Select(u => u.Unit.Name).FirstOrDefault() ?? "PCS",
                    StockLocationId = inv.StockLocationId,
                    StockLocationName = inv.StockLocation.Name,
                    QtyBaseUnit = inv.QtyBaseUnit,
                    UpdatedAt = inv.UpdatedAt
                })
                .ToListAsync();

            var result = new PagedResult<InventoryStockDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<InventoryStockDto>>.Ok(result));
        }

        // POST: api/inventory/adjust
        // Penyesuaian Stok Fisik Gudang (Stock Adjustment Opname)
        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustStock([FromBody] StockAdjustmentDto dto)
        {
            if (dto == null || dto.ItemId <= 0 || dto.StockLocationId <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("ItemId dan StockLocationId wajib diisi."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(inv => inv.ItemId == dto.ItemId && inv.StockLocationId == dto.StockLocationId);

            decimal oldQty = 0m;

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    ItemId = dto.ItemId,
                    StockLocationId = dto.StockLocationId,
                    QtyBaseUnit = dto.ActualQtyBaseUnit,
                    UpdatedAt = DateTime.Now
                };
                _context.Inventories.Add(inventory);
            }
            else
            {
                oldQty = inventory.QtyBaseUnit;
                inventory.QtyBaseUnit = dto.ActualQtyBaseUnit;
                inventory.UpdatedAt = DateTime.Now;
            }

            decimal diff = dto.ActualQtyBaseUnit - oldQty;

            // Catat Mutasi Kartu Stok (Stock Card)
            _context.StockCards.Add(new StockCard
            {
                LoggedAt = DateTime.Now,
                ItemId = dto.ItemId,
                StockLocationId = dto.StockLocationId,
                ReferenceType = StockReferenceType.Adjustment,
                ReferenceNumber = $"ADJ-{DateTime.Today:yyyyMMdd}",
                QtyTransacted = Math.Abs(diff),
                ConversionValueSnapshot = 1.0m,
                QtyInBase = diff > 0 ? diff : 0m,
                QtyOutBase = diff < 0 ? Math.Abs(diff) : 0m,
                BalanceBase = dto.ActualQtyBaseUnit,
                CreatedBy = userId > 0 ? userId : (long?)null
            });

            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Penyesuaian stok opname berhasil disimpan.", "Sukses"));
        }
    }
}
