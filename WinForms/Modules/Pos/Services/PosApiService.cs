/* =========================================================================
 * MODULE   : PosApiService
 * DESKRIPSI: Service API Kasir Penjualan Langsung POS yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.CustomerSupplier;
using Shared.DTOs.Pos;
using Shared.DTOs.Warehouse;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Pos.Services
{
    public class PosApiService : BaseApiService
    {
        // Scan barcode / SKU barang untuk cek harga kasir
        public async Task<PosScanResultModel> ScanBarcodeAsync(string barcode, decimal qty = 1.0m, long? priceLevelId = null)
        {
            var req = new CheckPriceRequestDto
            {
                Barcode = barcode,
                Qty = qty,
                PriceLevelId = priceLevelId
            };

            var res = await PostAsync<CheckPriceResponseDto>("/api/pos/check-price", req);
            if (res == null) return null;

            return new PosScanResultModel
            {
                ItemUnitId = (int)res.ItemUnitId,
                ItemId = (int)res.ItemId,
                Barcode = barcode,
                ItemCode = res.ItemCode,
                Code = res.ItemCode,
                ItemName = res.ItemName,
                Name = res.ItemName,
                UnitId = (int)res.ItemUnitId,
                UnitName = res.UnitName,
                SellingPrice = res.SellingPrice,
                CalculatedPrice = res.SellingPrice,
                ConversionValue = res.ConversionValue,
                PriceLevelId = (int)(res.PriceLevelId ?? 1),
                PriceLevelName = res.PriceLevelName ?? "ECER"
            };
        }

        // Overload compatibility for ScanBarcodeAsync(string barcode, int? customerId)
        public async Task<PosScanResultModel> ScanBarcodeAsync(string barcode, int? customerId)
        {
            return await ScanBarcodeAsync(barcode, 1.0m, null);
        }

        // Transaksi Pembayaran Kasir (Checkout POS)
        public async Task<PosTransactionModel> CreateTransactionAsync(PosTransactionRequest req)
        {
            DateTime? dueDate = null;
            if (!string.IsNullOrEmpty(req.DueDate) && DateTime.TryParse(req.DueDate, out var dt))
            {
                dueDate = dt;
            }

            var dto = new CheckoutRequestDto
            {
                CustomerId = req.CustomerId > 0 ? req.CustomerId : (long?)null,
                StockLocationId = req.WarehouseId > 0 ? req.WarehouseId : (req.StockLocationId > 0 ? req.StockLocationId : 1),
                DiscountAmount = req.DiscountAmount,
                PaymentMethodId = req.PaymentMethodId > 0 ? req.PaymentMethodId : 1,
                AmountPaid = req.CashPaid,
                DueDate = dueDate,
                Items = req.Items?.Select(i => new CheckoutItemDto
                {
                    ItemUnitId = i.ItemUnitId,
                    Qty = i.Qty,
                    SellingPrice = i.UnitPrice
                }).ToList() ?? new List<CheckoutItemDto>()
            };

            var res = await PostAsync<CheckoutResponseDto>("/api/pos/checkout", dto);
            if (res == null) return null;

            return new PosTransactionModel
            {
                Id = (int)res.SaleId,
                InvoiceNumber = res.InvoiceNumber,
                InvoiceNo = res.InvoiceNumber,
                TotalAmount = res.TotalAmount,
                GrandTotal = res.GrandTotal,
                TransactionDate = res.TransactionDate.ToString("yyyy-MM-dd HH:mm:ss")
            };
        }

        // Mengambil daftar pelanggan aktif
        public async Task<List<CustomerModel>> GetCustomersAsync()
        {
            var paged = await GetAsync<Shared.Common.PagedResult<CustomerDto>>("/api/customer?pageSize=500");
            if (paged?.Items == null) return new List<CustomerModel>();

            return paged.Items.Select(c => new CustomerModel
            {
                Id = (int)c.Id,
                Code = c.Code,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                PriceLevelId = (int)(c.PriceLevelId ?? 1),
                CreditLimit = c.CreditLimit
            }).ToList();
        }

        // Mengambil daftar lokasi gudang aktif
        public async Task<List<WarehouseModel>> GetWarehousesAsync()
        {
            var list = await GetAsync<List<StockLocationDto>>("/api/inventory/locations");
            if (list == null) return new List<WarehouseModel>();

            return list.Select(w => new WarehouseModel
            {
                Id = (int)w.Id,
                Name = w.Name
            }).ToList();
        }

        // Mengambil daftar metode pembayaran kasir aktif
        public async Task<List<PaymentMethodModel>> GetPaymentMethodsAsync()
        {
            var list = await GetAsync<List<PaymentMethodDto>>("/api/pos/payment-methods");
            if (list == null) return new List<PaymentMethodModel>();

            return list.Select(pm => new PaymentMethodModel
            {
                Id = (int)pm.Id,
                Code = pm.Code,
                Name = pm.Name,
                IsActive = pm.IsActive
            }).ToList();
        }
    }
}
