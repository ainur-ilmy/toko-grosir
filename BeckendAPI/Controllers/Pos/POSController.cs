/* =========================================================================
 * MODULE   : POSController
 * DESKRIPSI: Controller API Kasir Penjualan Langsung (Cek Harga Barcode, Checkout POS, dan Metode Pembayaran).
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
using Shared.DTOs.Pos;
using Shared.Enums;

namespace BeckendAPI.Controllers.Pos
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class POSController : ControllerBase
    {
        private readonly AppDbContext _context;

        public POSController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/pos/check-price
        // Cek harga barang presisi berdasarkan scan barcode / SKU dan tier kuantitas belanja
        [HttpPost("check-price")]
        public async Task<IActionResult> CheckPrice([FromBody] CheckPriceRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.Barcode))
            {
                return BadRequest(ApiResponse<object>.Fail("Barcode wajib diisi."));
            }

            var barcodeStr = request.Barcode.Trim();
            var qty = request.Qty > 0 ? request.Qty : 1.0m;

            // 1. Cari berdasarkan Barcode Satuan Kemasan
            var itemUnitBarcode = await _context.ItemUnitBarcodes
                .Include(b => b.ItemUnit)
                    .ThenInclude(u => u.Item)
                .Include(b => b.ItemUnit)
                    .ThenInclude(u => u.Unit)
                .Include(b => b.ItemUnit)
                    .ThenInclude(u => u.Prices)
                .FirstOrDefaultAsync(b => b.Barcode == barcodeStr);

            ItemUnit itemUnit = null;

            if (itemUnitBarcode != null)
            {
                itemUnit = itemUnitBarcode.ItemUnit;
            }
            else
            {
                // 2. Jika tidak ditemukan di barcode, cari berdasarkan Kode Barang Katalog
                var itemByCode = await _context.Items
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Unit)
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Prices)
                    .FirstOrDefaultAsync(i => i.Code == barcodeStr);

                if (itemByCode != null)
                {
                    itemUnit = itemByCode.ItemUnits.FirstOrDefault(u => u.IsBaseUnit) ?? itemByCode.ItemUnits.FirstOrDefault();
                }
            }

            if (itemUnit == null || itemUnit.Item == null)
            {
                return NotFound(ApiResponse<object>.Fail($"Barang dengan barcode/kode '{barcodeStr}' tidak ditemukan."));
            }

            // 3. Tentukan Price Level (Pilihan manual / dari Customer / Default ECER)
            long priceLevelId = request.PriceLevelId ?? 1;

            // 4. Cari Harga Grosir Bertingkat yang Cocok dengan MinQty Belanja
            var matchedPrice = itemUnit.Prices
                .Where(p => p.PriceLevelId == priceLevelId && p.IsActive && p.MinQty <= qty)
                .OrderByDescending(p => p.MinQty)
                .FirstOrDefault();

            var purchasePrice = matchedPrice?.PurchasePrice ?? 0m;
            var sellingPrice = matchedPrice?.SellingPrice ?? 0m;

            var responseData = new CheckPriceResponseDto
            {
                ItemId = itemUnit.Item.Id,
                ItemCode = itemUnit.Item.Code,
                ItemName = itemUnit.Item.Name,
                ItemUnitId = itemUnit.Id,
                UnitName = itemUnit.Unit?.Name ?? "PCS",
                ConversionValue = itemUnit.ConversionValue,
                PriceLevelId = priceLevelId,
                PriceLevelName = request.PriceLevelName ?? "ECER",
                PurchasePrice = purchasePrice,
                SellingPrice = sellingPrice,
                MatchedMinQty = matchedPrice?.MinQty ?? 1.0m
            };

            return Ok(ApiResponse<CheckPriceResponseDto>.Ok(responseData));
        }

        // POST: api/pos/checkout
        // Transaksi Pembayaran Kasir (Checkout, Pemotongan Stok Gudang, Pembuatan Faktur & Piutang jika Kredit)
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request?.Items == null || !request.Items.Any())
            {
                return BadRequest(ApiResponse<object>.Fail("Keranjang belanja tidak boleh kosong."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);
            var userName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Kasir";

            // Generate Nomor Faktur Penjualan (Format: INV-YYYYMMDD-XXXX)
            var todayStr = DateTime.Today.ToString("yyyyMMdd");
            var countToday = await _context.Sales.CountAsync(s => s.TransactionDate == DateTime.Today) + 1;
            var invoiceNumber = $"INV-{todayStr}-{countToday:D4}";

            decimal totalAmount = 0m;
            var saleDetails = new List<SaleDetail>();

            // Process Setiap Item Belanja
            foreach (var itemReq in request.Items)
            {
                var itemUnit = await _context.ItemUnits
                    .Include(u => u.Item)
                    .FirstOrDefaultAsync(u => u.Id == itemReq.ItemUnitId);

                if (itemUnit == null) continue;

                var subtotal = itemReq.SellingPrice * itemReq.Qty;
                totalAmount += subtotal;

                saleDetails.Add(new SaleDetail
                {
                    ItemUnitId = itemUnit.Id,
                    Qty = itemReq.Qty,
                    PriceSnapshot = itemReq.SellingPrice,
                    PurchasePriceSnapshot = 0m, // HPP snapshot
                    ConversionValueSnapshot = itemUnit.ConversionValue,
                    Subtotal = subtotal
                });

                // Potong Stok Fisik di Lokasi Gudang Toko (Base Unit Qty)
                var baseQtyOut = itemReq.Qty * itemUnit.ConversionValue;
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(inv => inv.ItemId == itemUnit.ItemId && inv.StockLocationId == request.StockLocationId);

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        ItemId = itemUnit.ItemId,
                        StockLocationId = request.StockLocationId,
                        QtyBaseUnit = 0m,
                        UpdatedAt = DateTime.Now
                    };
                    _context.Inventories.Add(inventory);
                }

                inventory.QtyBaseUnit -= baseQtyOut;
                inventory.UpdatedAt = DateTime.Now;

                // Catat Mutasi Kartu Stok Barang (Stock Card)
                _context.StockCards.Add(new StockCard
                {
                    LoggedAt = DateTime.Now,
                    ItemId = itemUnit.ItemId,
                    StockLocationId = request.StockLocationId,
                    ReferenceType = StockReferenceType.Sale,
                    ReferenceNumber = invoiceNumber,
                    ItemUnitId = itemUnit.Id,
                    QtyTransacted = itemReq.Qty,
                    ConversionValueSnapshot = itemUnit.ConversionValue,
                    QtyInBase = 0m,
                    QtyOutBase = baseQtyOut,
                    BalanceBase = inventory.QtyBaseUnit,
                    CreatedBy = userId > 0 ? userId : (long?)null
                });
            }

            var grandTotal = totalAmount - request.DiscountAmount;
            var changeAmount = Math.Max(0m, request.AmountPaid - grandTotal);
            var isCredit = request.AmountPaid < grandTotal;

            // Simpan Faktur Penjualan
            var sale = new Sale
            {
                InvoiceNumber = invoiceNumber,
                TransactionDate = DateTime.Today,
                CustomerId = request.CustomerId,
                StockLocationId = request.StockLocationId,
                TotalAmount = totalAmount,
                DiscountAmount = request.DiscountAmount,
                GrandTotal = grandTotal,
                Status = SaleStatus.Posted,
                PaymentStatus = isCredit ? (request.AmountPaid > 0 ? PaymentStatus.Partial : PaymentStatus.Unpaid) : PaymentStatus.Paid,
                DueDate = request.DueDate,
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Details = saleDetails
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // Simpan Catatan Pembayaran Kasir
            var payment = new SalesPayment
            {
                PaymentNumber = $"PAY-{invoiceNumber}",
                SalesId = sale.Id,
                PaymentMethodId = request.PaymentMethodId,
                PaidAt = DateTime.Now,
                AmountPaid = request.AmountPaid,
                ChangeAmount = changeAmount,
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now
            };
            _context.SalesPayments.Add(payment);

            // Jika Pembayaran Kredit (Piutang), Catat Tagihan Piutang Pelanggan
            if (isCredit && request.CustomerId.HasValue)
            {
                var remainingDebt = grandTotal - request.AmountPaid;
                _context.CustomerReceivables.Add(new CustomerReceivable
                {
                    CustomerId = request.CustomerId.Value,
                    SaleId = sale.Id,
                    TotalAmount = grandTotal,
                    RemainingAmount = remainingDebt,
                    DueDate = request.DueDate ?? DateTime.Today.AddDays(30),
                    Status = request.AmountPaid > 0 ? PaymentStatus.Partial : PaymentStatus.Unpaid,
                    CreatedBy = userId > 0 ? userId : (long?)null,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            var responseData = new CheckoutResponseDto
            {
                SaleId = sale.Id,
                InvoiceNumber = invoiceNumber,
                TotalAmount = totalAmount,
                DiscountAmount = request.DiscountAmount,
                GrandTotal = grandTotal,
                AmountPaid = request.AmountPaid,
                ChangeAmount = changeAmount,
                CashierName = userName,
                TransactionDate = DateTime.Now
            };

            return Ok(ApiResponse<CheckoutResponseDto>.Ok(responseData, "Transaksi kasir berhasil disimpan."));
        }

        // GET: api/pos/payment-methods
        // Mengambil daftar metode pembayaran kasir yang aktif (CASH, QRIS, BANK_TRANSFER)
        [HttpGet("payment-methods")]
        public async Task<IActionResult> GetPaymentMethods()
        {
            var list = await _context.PaymentMethods
                .Where(pm => pm.IsActive)
                .Select(pm => new PaymentMethodDto
                {
                    Id = pm.Id,
                    Code = pm.Code,
                    Name = pm.Name,
                    IsActive = pm.IsActive
                })
                .ToListAsync();

            return Ok(ApiResponse<List<PaymentMethodDto>>.Ok(list));
        }
    }
}
