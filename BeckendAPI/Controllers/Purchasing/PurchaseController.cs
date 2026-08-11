/* =========================================================================
 * MODULE   : PurchaseController
 * DESKRIPSI: Controller API Transaksi Pembelian Restock Supplier (Purchase Order) & Pelunasan Utang.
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
    public class PurchaseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PurchaseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/purchase
        // Mengambil daftar transaksi pembelian terpaginasi
        [HttpGet]
        public async Task<IActionResult> GetPurchases([FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.StockLocation)
                .Include(p => p.CreatedByUser)
                .Include(p => p.Payments)
                .Include(p => p.Returns)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(p => p.PurchaseNumber.ToLower().Contains(s) ||
                                         p.Supplier.Name.ToLower().Contains(s));
            }

            var totalCount = await query.CountAsync();
            var rawItems = await query
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = rawItems.Select(p =>
            {
                decimal totalPaid = p.Payments?.Sum(pm => pm.AmountPaid) ?? 0m;
                decimal totalRefund = p.Returns?.Sum(r => r.TotalRefundAmount) ?? 0m;
                decimal netAmount = Math.Max(0m, p.TotalAmount - totalRefund);
                decimal remaining = Math.Max(0m, netAmount - totalPaid);

                string payStatus = p.PaymentStatus.ToString().ToUpper();
                if (netAmount > 0 && remaining <= 0) payStatus = "PAID";
                else if (totalPaid > 0) payStatus = "PARTIAL";

                return new PurchaseOrderDto
                {
                    Id = p.Id,
                    PurchaseNumber = p.PurchaseNumber,
                    TransactionDate = p.TransactionDate,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name,
                    StockLocationId = p.StockLocationId,
                    StockLocationName = p.StockLocation.Name,
                    TotalAmount = netAmount,
                    PaidAmount = totalPaid,
                    RemainingAmount = remaining,
                    Status = p.Status.ToString().ToUpper(),
                    PaymentStatus = payStatus,
                    DueDate = p.DueDate,
                    CreatedByName = p.CreatedByUser != null ? p.CreatedByUser.Name : "System"
                };
            }).ToList();

            var result = new PagedResult<PurchaseOrderDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<PurchaseOrderDto>>.Ok(result));
        }

        // GET: api/purchase/{id}
        // Mengambil detail nota Purchase Order
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchaseById(long id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.StockLocation)
                .Include(p => p.Payments)
                .Include(p => p.Details)
                    .ThenInclude(d => d.ItemUnit)
                        .ThenInclude(u => u.Item)
                .Include(p => p.Details)
                    .ThenInclude(d => d.ItemUnit)
                        .ThenInclude(u => u.Unit)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return NotFound(ApiResponse<object>.Fail("Purchase Order tidak ditemukan."));

            decimal totalRefund = await _context.PurchaseReturns
                .Where(r => r.PurchaseId == id)
                .SumAsync(r => (decimal?)r.TotalRefundAmount) ?? 0m;

            decimal totalPaid = purchase.Payments?.Sum(p => p.AmountPaid) ?? 0m;
            decimal netAmount = Math.Max(0m, purchase.TotalAmount - totalRefund);
            decimal remaining = Math.Max(0m, netAmount - totalPaid);

            var dto = new PurchaseOrderDto
            {
                Id = purchase.Id,
                PurchaseNumber = purchase.PurchaseNumber,
                TransactionDate = purchase.TransactionDate,
                SupplierId = purchase.SupplierId,
                SupplierName = purchase.Supplier?.Name ?? "",
                StockLocationId = purchase.StockLocationId,
                StockLocationName = purchase.StockLocation?.Name ?? "",
                TotalAmount = netAmount,
                PaidAmount = totalPaid,
                RemainingAmount = remaining,
                Status = purchase.Status.ToString().ToUpper(),
                PaymentStatus = purchase.PaymentStatus.ToString().ToUpper(),
                DueDate = purchase.DueDate,
                Details = purchase.Details
                    .GroupBy(d => d.Id)
                    .Select(g => g.First())
                    .Select(d => new PurchaseOrderDetailDto
                    {
                        Id = d.Id,
                        PurchaseId = d.PurchaseId,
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

            return Ok(ApiResponse<PurchaseOrderDto>.Ok(dto));
        }

        // POST: api/purchase
        // Membuat Faktur Purchase Order Baru (Status Default: DRAFT)
        [HttpPost]
        public async Task<IActionResult> CreatePurchase([FromBody] PurchaseOrderDto dto)
        {
            if (dto == null || dto.SupplierId <= 0 || dto.Details == null || !dto.Details.Any())
            {
                return BadRequest(ApiResponse<object>.Fail("SupplierId dan rincian item barang wajib diisi."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            var countToday = await _context.Purchases.CountAsync(p => p.TransactionDate == DateTime.Today) + 1;
            var poNumber = $"PO-{DateTime.Today:yyyyMMdd}-{countToday:D4}";

            decimal totalAmount = 0m;
            var details = new List<PurchaseDetail>();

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

                if (itemUnit == null) continue;

                var subtotal = d.Qty * d.PriceSnapshot;
                totalAmount += subtotal;

                details.Add(new PurchaseDetail
                {
                    ItemUnitId = itemUnit.Id,
                    Qty = d.Qty,
                    PriceSnapshot = d.PriceSnapshot,
                    ConversionValueSnapshot = itemUnit.ConversionValue,
                    Subtotal = subtotal
                });
            }

            if (!details.Any())
            {
                return BadRequest(ApiResponse<object>.Fail("Tidak ada item barang yang valid dalam rincian PO. Silakan periksa kembali satuan produk."));
            }

            var purchase = new Purchase
            {
                PurchaseNumber = poNumber,
                TransactionDate = DateTime.Today,
                SupplierId = dto.SupplierId,
                StockLocationId = dto.StockLocationId > 0 ? dto.StockLocationId : 1,
                TotalAmount = totalAmount,
                Status = PurchaseStatus.Draft,
                PaymentStatus = PaymentStatus.Unpaid,
                DueDate = dto.DueDate ?? DateTime.Today.AddDays(30),
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Details = details
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            dto.Id = purchase.Id;
            dto.PurchaseNumber = poNumber;
            dto.TotalAmount = totalAmount;
            dto.Status = "DRAFT";

            return Ok(ApiResponse<PurchaseOrderDto>.Ok(dto, "Draft Purchase Order berhasil disimpan. Status: DRAFT."));
        }

        // PUT: api/purchase/{id}
        // Memperbarui data draft Purchase Order yang sudah ada
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePurchase(long id, [FromBody] PurchaseOrderDto dto)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Details)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return NotFound(ApiResponse<object>.Fail("Purchase Order tidak ditemukan."));

            if (purchase.Status != PurchaseStatus.Draft)
            {
                return BadRequest(ApiResponse<object>.Fail("Hanya Purchase Order berstatus DRAFT yang dapat diperbarui."));
            }

            if (dto.SupplierId > 0) purchase.SupplierId = dto.SupplierId;
            if (dto.StockLocationId > 0) purchase.StockLocationId = dto.StockLocationId;
            if (dto.DueDate.HasValue) purchase.DueDate = dto.DueDate.Value;

            if (dto.Details != null && dto.Details.Any())
            {
                _context.PurchaseDetails.RemoveRange(purchase.Details);

                decimal totalAmount = 0m;
                var newDetails = new List<PurchaseDetail>();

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

                    if (itemUnit == null) continue;

                    var subtotal = d.Qty * d.PriceSnapshot;
                    totalAmount += subtotal;

                    newDetails.Add(new PurchaseDetail
                    {
                        PurchaseId = purchase.Id,
                        ItemUnitId = itemUnit.Id,
                        Qty = d.Qty,
                        PriceSnapshot = d.PriceSnapshot,
                        ConversionValueSnapshot = itemUnit.ConversionValue,
                        Subtotal = subtotal
                    });
                }

                if (newDetails.Any())
                {
                    purchase.Details = newDetails;
                    purchase.TotalAmount = totalAmount;
                }
            }

            purchase.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            dto.Id = purchase.Id;
            dto.PurchaseNumber = purchase.PurchaseNumber;
            dto.TotalAmount = purchase.TotalAmount;
            dto.Status = "DRAFT";

            return Ok(ApiResponse<PurchaseOrderDto>.Ok(dto, "Draft Purchase Order berhasil diperbarui."));
        }

        // POST: api/purchase/{id}/post
        // Memposting Penerimaan Barang PO (Mengubah Status ke POSTED, menambah stok gudang, dan mencatat kartu stok)
        [HttpPost("{id}/post")]
        public async Task<IActionResult> PostPurchase(long id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Details)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return NotFound(ApiResponse<object>.Fail("Purchase Order tidak ditemukan."));

            if (purchase.Status == PurchaseStatus.Posted)
            {
                return BadRequest(ApiResponse<object>.Fail("Purchase Order ini sudah dalam status POSTED."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            foreach (var d in purchase.Details)
            {
                var itemUnit = await _context.ItemUnits.FindAsync(d.ItemUnitId);
                if (itemUnit == null) continue;

                var baseQtyIn = d.Qty * (d.ConversionValueSnapshot > 0 ? d.ConversionValueSnapshot : itemUnit.ConversionValue);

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

                inventory.QtyBaseUnit += baseQtyIn;
                inventory.UpdatedAt = DateTime.Now;

                _context.StockCards.Add(new StockCard
                {
                    LoggedAt = DateTime.Now,
                    ItemId = itemUnit.ItemId,
                    UnitId = itemUnit.UnitId,
                    StockLocationId = purchase.StockLocationId,
                    ReferenceType = StockReferenceType.Purchase,
                    ReferenceNumber = purchase.PurchaseNumber,
                    ItemUnitId = itemUnit.Id,
                    QtyTransacted = d.Qty,
                    ConversionValueSnapshot = d.ConversionValueSnapshot > 0 ? d.ConversionValueSnapshot : itemUnit.ConversionValue,
                    QtyInBase = baseQtyIn,
                    QtyOutBase = 0m,
                    BalanceBase = inventory.QtyBaseUnit,
                    CreatedBy = userId > 0 ? userId : (long?)null
                });
            }

            purchase.Status = PurchaseStatus.Posted;
            purchase.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Purchase Order berhasil diposting. Stok gudang dan kartu stok telah ditambahkan.", "Sukses"));
        }

        // POST: api/purchase/{id}/pay
        // Mencatat pembayaran pelunasan utang ke supplier
        [HttpPost("{id}/pay")]
        public async Task<IActionResult> PayPayable(long id, [FromBody] PayablePaymentRequest dto)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Payments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return NotFound(ApiResponse<object>.Fail("Nota PO / Utang tidak ditemukan."));

            if (purchase.Status != PurchaseStatus.Posted)
            {
                return BadRequest(ApiResponse<object>.Fail("Pembayaran utang hanya dapat dilakukan untuk PO berstatus POSTED."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            decimal amountToPay = dto.AmountPaid > 0 ? dto.AmountPaid : dto.Amount;
            if (amountToPay <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("Nominal pembayaran harus lebih dari 0."));
            }

            var countToday = await _context.PurchasePayments.CountAsync(p => p.PaidAt.Date == DateTime.Today) + 1;
            var payNumber = $"PAY-{DateTime.Today:yyyyMMdd}-{countToday:D4}";

            var payment = new PurchasePayment
            {
                PaymentNumber = payNumber,
                PurchaseId = purchase.Id,
                PaymentMethodId = dto.PaymentMethodId > 0 ? dto.PaymentMethodId : 1,
                PaidAt = DateTime.Now,
                AmountPaid = amountToPay,
                Notes = dto.Notes,
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now
            };

            _context.PurchasePayments.Add(payment);

            decimal totalRefund = await _context.PurchaseReturns
                .Where(r => r.PurchaseId == id)
                .SumAsync(r => (decimal?)r.TotalRefundAmount) ?? 0m;

            decimal totalPaid = purchase.Payments.Sum(p => p.AmountPaid) + amountToPay;
            decimal netAmount = Math.Max(0m, purchase.TotalAmount - totalRefund);

            if (totalPaid >= netAmount)
            {
                purchase.PaymentStatus = PaymentStatus.Paid;
            }
            else
            {
                purchase.PaymentStatus = PaymentStatus.Partial;
            }

            purchase.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok($"Pembayaran utang sebesar Rp {amountToPay:N0} berhasil dicatat.", "Sukses"));
        }

        // GET: api/purchase/{id}/payments
        // Mengambil riwayat pembayaran utang PO
        [HttpGet("{id}/payments")]
        public async Task<IActionResult> GetPaymentHistory(long id)
        {
            var payments = await _context.PurchasePayments
                .Include(p => p.PaymentMethod)
                .Where(p => p.PurchaseId == id)
                .OrderByDescending(p => p.Id)
                .Select(p => new PurchasePaymentDto
                {
                    Id = p.Id,
                    PaymentNumber = p.PaymentNumber,
                    PurchaseId = p.PurchaseId,
                    PaymentMethodId = p.PaymentMethodId,
                    PaymentMethodName = p.PaymentMethod != null ? p.PaymentMethod.Name : "Tunai / Cash",
                    PaidAt = p.PaidAt,
                    AmountPaid = p.AmountPaid,
                    Notes = p.Notes
                })
                .ToListAsync();

            return Ok(ApiResponse<List<PurchasePaymentDto>>.Ok(payments));
        }

        // DELETE: api/purchase/{id}
        // Menghapus draft Purchase Order
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchase(long id)
        {
            var purchase = await _context.Purchases.FindAsync(id);
            if (purchase == null) return NotFound(ApiResponse<object>.Fail("Purchase Order tidak ditemukan."));

            if (purchase.Status != PurchaseStatus.Draft)
            {
                return BadRequest(ApiResponse<object>.Fail("Hanya Purchase Order berstatus DRAFT yang dapat dihapus."));
            }

            _context.Purchases.Remove(purchase);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Draft Purchase Order berhasil dihapus.", "Sukses"));
        }
    }
}
