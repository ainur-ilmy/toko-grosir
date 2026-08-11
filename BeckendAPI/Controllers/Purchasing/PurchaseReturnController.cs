/* =========================================================================
 * MODULE   : PurchaseReturnController
 * DESKRIPSI: Controller API Transaksi Retur Pembelian Supplier (PurchaseReturn).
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
using Shared.DTOs.Purchasing;
using Shared.Enums;

namespace BeckendAPI.Controllers.Purchasing
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchaseReturnController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PurchaseReturnController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/purchasereturn
        // Mengambil daftar transaksi retur pembelian terpaginasi
        [HttpGet]
        public async Task<IActionResult> GetReturns([FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.PurchaseReturns
                .Include(r => r.Purchase)
                    .ThenInclude(p => p.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(r => r.ReturnNumber.ToLower().Contains(s) ||
                                         r.Purchase.PurchaseNumber.ToLower().Contains(s) ||
                                         r.Purchase.Supplier.Name.ToLower().Contains(s));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new PurchaseReturnDto
                {
                    Id = r.Id,
                    ReturnNumber = r.ReturnNumber,
                    PurchaseId = r.PurchaseId,
                    PurchaseNumber = r.Purchase.PurchaseNumber,
                    SupplierName = r.Purchase.Supplier.Name,
                    TransactionDate = r.TransactionDate,
                    RefundType = r.RefundType.ToString().ToUpper(),
                    TotalRefundAmount = r.TotalRefundAmount,
                    Reason = r.Reason,
                    Status = "POSTED"
                })
                .ToListAsync();

            var result = new PagedResult<PurchaseReturnDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<PurchaseReturnDto>>.Ok(result));
        }

        // GET: api/purchasereturn/{id}
        // Mengambil detail nota retur pembelian
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReturnById(long id)
        {
            var ret = await _context.PurchaseReturns
                .Include(r => r.Purchase)
                    .ThenInclude(p => p.Supplier)
                .Include(r => r.Details)
                    .ThenInclude(d => d.ItemUnit)
                        .ThenInclude(u => u.Item)
                .Include(r => r.Details)
                    .ThenInclude(d => d.ItemUnit)
                        .ThenInclude(u => u.Unit)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (ret == null) return NotFound(ApiResponse<object>.Fail("Transaksi retur tidak ditemukan."));

            var dto = new PurchaseReturnDto
            {
                Id = ret.Id,
                ReturnNumber = ret.ReturnNumber,
                PurchaseId = ret.PurchaseId,
                PurchaseNumber = ret.Purchase?.PurchaseNumber ?? "",
                SupplierName = ret.Purchase?.Supplier?.Name ?? "",
                TransactionDate = ret.TransactionDate,
                RefundType = ret.RefundType.ToString().ToUpper(),
                TotalRefundAmount = ret.TotalRefundAmount,
                Reason = ret.Reason,
                Status = "POSTED",
                Details = ret.Details
                    .GroupBy(d => d.Id)
                    .Select(g => g.First())
                    .Select(d => new PurchaseReturnDetailDto
                    {
                        Id = d.Id,
                        PurchaseReturnId = d.PurchaseReturnId,
                        ItemUnitId = d.ItemUnitId,
                        ItemId = d.ItemUnit?.ItemId ?? 0,
                        UnitId = d.ItemUnit?.UnitId ?? 0,
                        ItemName = d.ItemUnit?.Item?.Name ?? "",
                        UnitName = d.ItemUnit?.Unit?.Name ?? "",
                        Qty = d.Qty,
                        PriceSnapshot = d.PriceSnapshot,
                        Subtotal = d.Subtotal
                    }).ToList()
            };

            return Ok(ApiResponse<PurchaseReturnDto>.Ok(dto));
        }

        // POST: api/purchasereturn
        // Membuat dan memposting transaksi retur pembelian supplier
        [HttpPost]
        public async Task<IActionResult> CreateReturn([FromBody] PurchaseReturnDto dto)
        {
            if (dto == null || (dto.PurchaseId <= 0 && dto.PurchaseOrderId <= 0) || dto.Details == null || !dto.Details.Any())
            {
                return BadRequest(ApiResponse<object>.Fail("PurchaseId dan rincian item barang retur wajib diisi."));
            }

            long poId = dto.PurchaseId > 0 ? dto.PurchaseId : dto.PurchaseOrderId;
            var purchase = await _context.Purchases
                .Include(p => p.Details)
                .FirstOrDefaultAsync(p => p.Id == poId);

            if (purchase == null)
            {
                return NotFound(ApiResponse<object>.Fail("Faktur Purchase Order rujukan tidak ditemukan."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            var countToday = await _context.PurchaseReturns.CountAsync(r => r.TransactionDate == DateTime.Today) + 1;
            var retNumber = $"RET-{DateTime.Today:yyyyMMdd}-{countToday:D4}";

            decimal totalRefund = 0m;
            var details = new List<PurchaseReturnDetail>();

            foreach (var d in dto.Details)
            {
                ItemUnit itemUnit = null;

                if (d.ItemUnitId > 0)
                {
                    itemUnit = await _context.ItemUnits.FindAsync(d.ItemUnitId);
                }

                if (itemUnit == null && d.ItemId > 0)
                {
                    if (d.UnitId > 0)
                    {
                        itemUnit = await _context.ItemUnits.FirstOrDefaultAsync(u => u.ItemId == d.ItemId && u.UnitId == d.UnitId);
                    }
                    if (itemUnit == null)
                    {
                        itemUnit = await _context.ItemUnits.FirstOrDefaultAsync(u => u.ItemId == d.ItemId && u.IsBaseUnit)
                                ?? await _context.ItemUnits.FirstOrDefaultAsync(u => u.ItemId == d.ItemId);
                    }
                }

                if (itemUnit == null || d.Qty <= 0) continue;

                var subtotal = d.Qty * d.PriceSnapshot;
                totalRefund += subtotal;

                details.Add(new PurchaseReturnDetail
                {
                    ItemUnitId = itemUnit.Id,
                    Qty = d.Qty,
                    PriceSnapshot = d.PriceSnapshot,
                    Subtotal = subtotal
                });

                // Potong stok fisik gudang
                var baseQtyOut = d.Qty * itemUnit.ConversionValue;
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(inv => inv.ItemId == itemUnit.ItemId && inv.StockLocationId == purchase.StockLocationId);

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        ItemId = itemUnit.ItemId,
                        StockLocationId = purchase.StockLocationId,
                        QtyBaseUnit = 0m,
                        UpdatedAt = DateTime.Now
                    };
                    _context.Inventories.Add(inventory);
                }

                inventory.QtyBaseUnit -= baseQtyOut;
                inventory.UpdatedAt = DateTime.Now;

                // Catat mutasi kartu stok
                _context.StockCards.Add(new StockCard
                {
                    LoggedAt = DateTime.Now,
                    ItemId = itemUnit.ItemId,
                    UnitId = itemUnit.UnitId,
                    StockLocationId = purchase.StockLocationId,
                    ReferenceType = StockReferenceType.PurchaseReturn,
                    ReferenceNumber = retNumber,
                    ItemUnitId = itemUnit.Id,
                    QtyTransacted = d.Qty,
                    ConversionValueSnapshot = itemUnit.ConversionValue,
                    QtyInBase = 0m,
                    QtyOutBase = baseQtyOut,
                    BalanceBase = inventory.QtyBaseUnit,
                    CreatedBy = userId > 0 ? userId : (long?)null
                });
            }

            if (!details.Any())
            {
                return BadRequest(ApiResponse<object>.Fail("Tidak ada item retur yang valid. Periksa jumlah Qty barang diretur."));
            }

            var pReturn = new PurchaseReturn
            {
                ReturnNumber = retNumber,
                PurchaseId = purchase.Id,
                TransactionDate = DateTime.Today,
                RefundType = RefundType.CutDebt,
                TotalRefundAmount = totalRefund,
                Reason = dto.Reason ?? dto.Notes ?? "Barang Rusak / Kadaluarsa",
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Details = details
            };

            _context.PurchaseReturns.Add(pReturn);
            await _context.SaveChangesAsync();

            dto.Id = pReturn.Id;
            dto.ReturnNumber = retNumber;
            dto.TotalRefundAmount = totalRefund;
            dto.Status = "POSTED";

            return Ok(ApiResponse<PurchaseReturnDto>.Ok(dto, "Retur pembelian supplier berhasil diposting. Stok gudang dan kartu stok telah diperbarui."));
        }

        // DELETE: api/purchasereturn/{id}
        // Menghapus / membatalkan transaksi retur pembelian
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReturn(long id)
        {
            var ret = await _context.PurchaseReturns
                .Include(r => r.Details)
                .Include(r => r.Purchase)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (ret == null) return NotFound(ApiResponse<object>.Fail("Transaksi retur tidak ditemukan."));

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            // Pulihkan stok gudang
            foreach (var d in ret.Details)
            {
                var itemUnit = await _context.ItemUnits.FindAsync(d.ItemUnitId);
                if (itemUnit == null) continue;

                var baseQtyIn = d.Qty * itemUnit.ConversionValue;
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(inv => inv.ItemId == itemUnit.ItemId && inv.StockLocationId == ret.Purchase.StockLocationId);

                if (inventory != null)
                {
                    inventory.QtyBaseUnit += baseQtyIn;
                    inventory.UpdatedAt = DateTime.Now;

                    _context.StockCards.Add(new StockCard
                    {
                        LoggedAt = DateTime.Now,
                        ItemId = itemUnit.ItemId,
                        UnitId = itemUnit.UnitId,
                        StockLocationId = ret.Purchase.StockLocationId,
                        ReferenceType = StockReferenceType.PurchaseReturn,
                        ReferenceNumber = $"CANCEL-{ret.ReturnNumber}",
                        ItemUnitId = itemUnit.Id,
                        QtyTransacted = d.Qty,
                        ConversionValueSnapshot = itemUnit.ConversionValue,
                        QtyInBase = baseQtyIn,
                        QtyOutBase = 0m,
                        BalanceBase = inventory.QtyBaseUnit,
                        CreatedBy = userId > 0 ? userId : (long?)null
                    });
                }
            }

            _context.PurchaseReturns.Remove(ret);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Transaksi retur pembelian berhasil dibatalkan. Stok gudang telah dipulihkan.", "Sukses"));
        }
    }
}
