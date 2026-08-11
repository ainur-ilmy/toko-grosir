/* =========================================================================
 * MODULE   : PurchasingApiService
 * DESKRIPSI: Service API Pembelian Restock Supplier yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.CustomerSupplier;
using Shared.DTOs.MasterBarang;
using Shared.DTOs.MasterKategoriSatuan;
using Shared.DTOs.Pos;
using Shared.DTOs.Purchasing;
using Shared.DTOs.Warehouse;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Services
{
    public class PurchasingApiService : BaseApiService
    {
        // Mengambil daftar transaksi pembelian terpaginasi (/api/purchase)
        public async Task<List<PurchaseOrderModel>> GetPurchaseOrdersAsync(string search = null, int page = 1)
        {
            var url = $"/api/purchase?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";

            var paged = await GetAsync<Shared.Common.PagedResult<PurchaseOrderDto>>(url);
            if (paged?.Items == null) return new List<PurchaseOrderModel>();

            return paged.Items.Select(p => new PurchaseOrderModel
            {
                Id = (int)p.Id,
                PurchaseNumber = p.PurchaseNumber,
                PoNo = p.PurchaseNumber,
                SupplierId = (int)p.SupplierId,
                SupplierName = p.SupplierName,
                WarehouseId = (int)p.StockLocationId,
                WarehouseName = p.StockLocationName,
                TotalAmount = p.TotalAmount,
                PaidAmount = p.PaidAmount,
                RemainingAmount = p.RemainingAmount,
                Status = p.Status,
                PaymentStatus = p.PaymentStatus,
                TransactionDate = p.TransactionDate.ToString("yyyy-MM-dd"),
                OrderDate = p.TransactionDate.ToString("yyyy-MM-dd")
            }).ToList();
        }

        // Mengambil detail Purchase Order berdasarkan ID
        public async Task<PurchaseOrderModel> GetPurchaseOrderByIdAsync(int id)
        {
            var dto = await GetAsync<PurchaseOrderDto>($"/api/purchase/{id}");
            if (dto == null) return null;

            return new PurchaseOrderModel
            {
                Id = (int)dto.Id,
                PurchaseNumber = dto.PurchaseNumber,
                PoNo = dto.PurchaseNumber,
                SupplierId = (int)dto.SupplierId,
                SupplierName = dto.SupplierName,
                WarehouseId = (int)dto.StockLocationId,
                WarehouseName = dto.StockLocationName,
                TotalAmount = dto.TotalAmount,
                PaidAmount = dto.PaidAmount,
                RemainingAmount = dto.RemainingAmount,
                Status = dto.Status,
                PaymentStatus = dto.PaymentStatus,
                TransactionDate = dto.TransactionDate.ToString("yyyy-MM-dd"),
                OrderDate = dto.TransactionDate.ToString("yyyy-MM-dd"),
                Details = dto.Details?.Select(d => new PurchaseOrderDetailModel
                {
                    Id = (int)d.Id,
                    PurchaseId = (int)d.PurchaseId,
                    ItemUnitId = (int)d.ItemUnitId,
                    JsonItemId = (int)d.ItemId,
                    JsonUnitId = (int)d.UnitId,
                    JsonItemName = d.ItemName,
                    JsonUnitName = d.UnitName,
                    Qty = d.Qty,
                    PriceSnapshot = d.PriceSnapshot,
                    Subtotal = d.Subtotal
                }).ToList() ?? new List<PurchaseOrderDetailModel>()
            };
        }

        // Menyimpan data PurchaseOrder baru
        public async Task<PurchaseOrderModel> CreatePurchaseOrderAsync(PurchaseOrderRequest req)
        {
            var dto = new PurchaseOrderDto
            {
                SupplierId = req.SupplierId,
                StockLocationId = req.WarehouseId > 0 ? req.WarehouseId : (req.StockLocationId > 0 ? req.StockLocationId : 1),
                Details = req.Items?.Select(i => new PurchaseOrderDetailDto
                {
                    ItemUnitId = i.ItemUnitId,
                    ItemId = i.ItemId,
                    UnitId = i.UnitId,
                    Qty = i.Qty,
                    PriceSnapshot = i.CostPrice > 0 ? i.CostPrice : i.PriceSnapshot
                }).ToList() ?? new List<PurchaseOrderDetailDto>()
            };

            var res = await PostAsync<PurchaseOrderDto>("/api/purchase", dto);
            if (res == null) return null;

            return new PurchaseOrderModel
            {
                Id = (int)res.Id,
                PurchaseNumber = res.PurchaseNumber,
                PoNo = res.PurchaseNumber,
                SupplierId = (int)res.SupplierId,
                SupplierName = res.SupplierName,
                WarehouseId = (int)res.StockLocationId,
                WarehouseName = res.StockLocationName,
                TotalAmount = res.TotalAmount,
                Status = res.Status,
                PaymentStatus = res.PaymentStatus,
                TransactionDate = res.TransactionDate.ToString("yyyy-MM-dd"),
                OrderDate = res.TransactionDate.ToString("yyyy-MM-dd")
            };
        }

        // Memperbarui data PurchaseOrder yang sudah ada
        public async Task<PurchaseOrderModel> UpdatePurchaseOrderAsync(int id, PurchaseOrderRequest req)
        {
            var dto = new PurchaseOrderDto
            {
                Id = id,
                SupplierId = req.SupplierId,
                StockLocationId = req.WarehouseId > 0 ? req.WarehouseId : (req.StockLocationId > 0 ? req.StockLocationId : 1),
                Details = req.Items?.Select(i => new PurchaseOrderDetailDto
                {
                    ItemUnitId = i.ItemUnitId,
                    ItemId = i.ItemId,
                    UnitId = i.UnitId,
                    Qty = i.Qty,
                    PriceSnapshot = i.CostPrice > 0 ? i.CostPrice : i.PriceSnapshot
                }).ToList() ?? new List<PurchaseOrderDetailDto>()
            };

            var res = await PutAsync<PurchaseOrderDto>($"/api/purchase/{id}", dto);
            if (res == null) return null;

            return new PurchaseOrderModel
            {
                Id = (int)res.Id,
                PurchaseNumber = res.PurchaseNumber,
                PoNo = res.PurchaseNumber,
                SupplierId = (int)res.SupplierId,
                SupplierName = res.SupplierName,
                WarehouseId = (int)res.StockLocationId,
                WarehouseName = res.StockLocationName,
                TotalAmount = res.TotalAmount,
                Status = res.Status,
                PaymentStatus = res.PaymentStatus,
                TransactionDate = res.TransactionDate.ToString("yyyy-MM-dd"),
                OrderDate = res.TransactionDate.ToString("yyyy-MM-dd")
            };
        }

        public async Task<bool> ReceivePurchaseOrderAsync(int poId)
        {
            await PostAsync<object>($"/api/purchase/{poId}/post", null);
            return true;
        }

        public async Task<bool> DeletePurchaseOrderAsync(int poId)
        {
            await DeleteAsync<object>($"/api/purchase/{poId}");
            return true;
        }

        // Mengambil daftar utang usaha supplier (Hanya PO berstatus POSTED/RECEIVED yang belum lunas penuh)
        public async Task<List<SupplierPayableModel>> GetPayablesAsync(string search = null, int page = 1)
        {
            var pos = await GetPurchaseOrdersAsync(search, page);
            // Filter HANYA nota PO yang sudah POSTED / RECEIVED
            var postedPos = pos.Where(p => p.Status == "POSTED" || p.Status == "RECEIVED").ToList();

            return postedPos.Select(p => new SupplierPayableModel
            {
                Id = p.Id,
                SupplierName = p.SupplierName,
                PurchaseNumber = p.PoNoDisplay,
                InvoiceNo = p.PoNoDisplay,
                TotalAmount = p.TotalAmount,
                PaidAmount = p.PaidAmount,
                RemainingAmount = p.RemainingAmount,
                Status = p.PaymentStatus,
                PaymentStatus = p.PaymentStatus
            }).ToList();
        }

        // Mencatat pembayaran pelunasan utang ke supplier
        public async Task<bool> PayPayableAsync(int payableId, TokoGrosirDesktop.Modules.Purchasing.Models.PayablePaymentRequest req)
        {
            var dto = new Shared.DTOs.Purchasing.PayablePaymentRequest
            {
                Amount = req.AmountPaid > 0 ? req.AmountPaid : req.Amount,
                AmountPaid = req.AmountPaid > 0 ? req.AmountPaid : req.Amount,
                PaymentMethodId = req.PaymentMethodId,
                Notes = req.Notes
            };

            await PostAsync<object>($"/api/purchase/{payableId}/pay", dto);
            return true;
        }

        // Mengambil daftar riwayat pembayaran utang
        public async Task<List<PurchasePaymentHistoryModel>> GetPaymentHistoryAsync(int payableId)
        {
            var list = await GetAsync<List<PurchasePaymentDto>>($"/api/purchase/{payableId}/payments");
            if (list == null) return new List<PurchasePaymentHistoryModel>();

            return list.Select(p => new PurchasePaymentHistoryModel
            {
                Id = (int)p.Id,
                PaymentNumber = p.PaymentNumber,
                PurchaseId = (int)p.PurchaseId,
                PaidAt = p.PaidAt.ToString("yyyy-MM-dd HH:mm:ss"),
                AmountPaid = p.AmountPaid,
                PaymentMethodId = (int)p.PaymentMethodId,
                PaymentMethod = new PaymentMethodModel { Id = (int)p.PaymentMethodId, Name = p.PaymentMethodName },
                Notes = p.Notes
            }).ToList();
        }

        // Mengambil daftar transaksi retur pembelian terpaginasi (/api/purchasereturn)
        public async Task<List<PurchaseReturnModel>> GetPurchaseReturnsAsync(string search = null, int page = 1)
        {
            var url = $"/api/purchasereturn?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";

            var paged = await GetAsync<Shared.Common.PagedResult<PurchaseReturnDto>>(url);
            if (paged?.Items == null) return new List<PurchaseReturnModel>();

            return paged.Items.Select(r => new PurchaseReturnModel
            {
                Id = (int)r.Id,
                ReturnNo = r.ReturnNumber,
                ReturnNumber = r.ReturnNumber,
                PurchaseId = (int)r.PurchaseId,
                PoNo = r.PurchaseNumber,
                SupplierName = r.SupplierName,
                TotalRefundAmount = r.TotalRefundAmount,
                RefundType = r.RefundType,
                Status = r.Status,
                ReturnDate = r.TransactionDate.ToString("yyyy-MM-dd"),
                TransactionDate = r.TransactionDate.ToString("yyyy-MM-dd"),
                Reason = r.Reason,
                Notes = r.Notes
            }).ToList();
        }

        // Membuat dan memposting transaksi retur pembelian supplier baru
        public async Task<PurchaseReturnModel> CreatePurchaseReturnAsync(PurchaseReturnRequest req)
        {
            var dto = new PurchaseReturnDto
            {
                PurchaseId = req.PurchaseId > 0 ? req.PurchaseId : req.PurchaseOrderId,
                PurchaseOrderId = req.PurchaseOrderId > 0 ? req.PurchaseOrderId : req.PurchaseId,
                RefundType = req.RefundType ?? "CUT_DEBT",
                Reason = req.Reason ?? req.Notes ?? "Barang Rusak / Kadaluarsa",
                Notes = req.Notes,
                Details = req.Items?.Select(i => new PurchaseReturnDetailDto
                {
                    ItemUnitId = i.ItemUnitId,
                    ItemId = i.ItemId,
                    UnitId = i.UnitId,
                    Qty = i.Qty,
                    PriceSnapshot = i.PriceSnapshot > 0 ? i.PriceSnapshot : i.CostPrice
                }).ToList() ?? new List<PurchaseReturnDetailDto>()
            };

            var res = await PostAsync<PurchaseReturnDto>("/api/purchasereturn", dto);
            if (res == null) return null;

            return new PurchaseReturnModel
            {
                Id = (int)res.Id,
                ReturnNo = res.ReturnNumber,
                ReturnNumber = res.ReturnNumber,
                PurchaseId = (int)res.PurchaseId,
                PoNo = res.PurchaseNumber,
                SupplierName = res.SupplierName,
                TotalRefundAmount = res.TotalRefundAmount,
                RefundType = res.RefundType,
                Status = res.Status,
                ReturnDate = res.TransactionDate.ToString("yyyy-MM-dd"),
                TransactionDate = res.TransactionDate.ToString("yyyy-MM-dd")
            };
        }

        public async Task<PurchaseReturnModel> UpdatePurchaseReturnAsync(int returnId, PurchaseReturnRequest req)
        {
            return await CreatePurchaseReturnAsync(req);
        }

        public async Task<PurchaseReturnModel> PostPurchaseReturnAsync(int returnId)
        {
            return new PurchaseReturnModel { Id = returnId, Status = "POSTED" };
        }

        public async Task<PurchaseReturnModel> ReopenPurchaseReturnDraftAsync(int returnId)
        {
            return new PurchaseReturnModel { Id = returnId, Status = "DRAFT" };
        }

        public async Task<bool> DeletePurchaseReturnAsync(int returnId)
        {
            await DeleteAsync<object>($"/api/purchasereturn/{returnId}");
            return true;
        }

        public async Task<List<SupplierModel>> GetSuppliersAsync()
        {
            var paged = await GetAsync<Shared.Common.PagedResult<SupplierDto>>("/api/supplier?pageSize=500");
            if (paged?.Items == null) return new List<SupplierModel>();

            return paged.Items.Select(s => new SupplierModel
            {
                Id = (int)s.Id,
                Code = s.Code,
                Name = s.Name,
                Phone = s.Phone,
                Address = s.Address
            }).ToList();
        }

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

        public async Task<List<ItemModel>> GetItemsAsync()
        {
            var paged = await GetAsync<Shared.Common.PagedResult<ItemDto>>("/api/item?pageSize=500");
            if (paged?.Items == null) return new List<ItemModel>();

            return paged.Items.Select(i => new ItemModel
            {
                Id = (int)i.Id,
                Code = i.Code,
                Name = i.Name,
                CategoryId = (int)(i.CategoryId ?? 0),
                JsonCategoryName = i.CategoryName
            }).ToList();
        }

        public async Task<List<UnitModel>> GetUnitsAsync()
        {
            var list = await GetAsync<List<UnitDto>>("/api/unit");
            if (list == null) return new List<UnitModel>();

            return list.Select(u => new UnitModel
            {
                Id = (int)u.Id,
                Name = u.Name,
                Description = u.Description
            }).ToList();
        }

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
