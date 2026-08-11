/* =========================================================================
 * MODULE   : WarehouseApiService
 * DESKRIPSI: Service API Gudang & Logistik Stok yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.MasterBarang;
using Shared.DTOs.Warehouse;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Warehouse.Services
{
    public class WarehouseApiService : BaseApiService
    {
        // Mengambil daftar lokasi gudang (/api/inventory/locations)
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

        public async Task<WarehouseModel> CreateWarehouseAsync(WarehouseRequest req)
        {
            return null;
        }

        public async Task<WarehouseModel> UpdateWarehouseAsync(int id, WarehouseRequest req)
        {
            return null;
        }

        public async Task<bool> DeleteWarehouseAsync(int id)
        {
            return true;
        }

        // Mengambil stok fisik gudang terpaginasi (/api/inventory/stocks)
        public async Task<List<InventoryStockModel>> GetInventoryStocksAsync(string search = null, int? warehouseId = null, int page = 1)
        {
            var url = $"/api/inventory/stocks?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";
            if (warehouseId.HasValue) url += $"&stockLocationId={warehouseId.Value}";

            var paged = await GetAsync<Shared.Common.PagedResult<InventoryStockDto>>(url);
            if (paged?.Items == null) return new List<InventoryStockModel>();

            return paged.Items.Select(inv => new InventoryStockModel
            {
                ItemId = (int)inv.ItemId,
                ItemCode = inv.ItemCode,
                ItemName = inv.ItemName,
                WarehouseId = (int)inv.StockLocationId,
                WarehouseName = inv.StockLocationName,
                QtyBaseUnit = inv.QtyBaseUnit
            }).ToList();
        }

        public async Task<List<InventoryStockModel>> GetCriticalStocksAsync()
        {
            return await GetInventoryStocksAsync();
        }

        public async Task<List<StockCardModel>> GetStockCardsAsync(int itemId, int? warehouseId = null)
        {
            return new List<StockCardModel>();
        }

        public async Task<List<StockAdjustmentModel>> GetStockAdjustmentsAsync()
        {
            return new List<StockAdjustmentModel>();
        }

        // Penyesuaian stok opname (/api/inventory/adjust)
        public async Task<StockAdjustmentModel> CreateStockAdjustmentAsync(StockAdjustmentRequest req)
        {
            var dto = new StockAdjustmentDto
            {
                ItemId = req.ItemId,
                StockLocationId = req.WarehouseId > 0 ? req.WarehouseId : 1,
                ActualQtyBaseUnit = req.ActualQty,
                Reason = req.Reason
            };

            await PostAsync<string>("/api/inventory/adjust", dto);
            return new StockAdjustmentModel();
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
    }
}
