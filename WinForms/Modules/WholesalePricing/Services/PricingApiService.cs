/* =========================================================================
 * MODULE   : PricingApiService
 * DESKRIPSI: Service API Tingkat Harga Grosir Tiering yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.MasterBarang;
using Shared.DTOs.WholesalePricing;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Services
{
    public class PricingApiService : BaseApiService
    {
        // Mengambil daftar tingkat harga (/api/pricing/levels)
        public async Task<List<PriceLevelModel>> GetPriceLevelsAsync()
        {
            var list = await GetAsync<List<PriceLevelDto>>("/api/pricing/levels");
            if (list == null) return new List<PriceLevelModel>();

            return list.Select(pl => new PriceLevelModel
            {
                Id = (int)pl.Id,
                Name = pl.Name,
                Description = pl.Description
            }).ToList();
        }

        public async Task<PriceLevelModel> GetPriceLevelByIdAsync(int id)
        {
            var levels = await GetPriceLevelsAsync();
            return levels.FirstOrDefault(pl => pl.Id == id);
        }

        public async Task<PriceLevelModel> CreatePriceLevelAsync(PriceLevelRequest req)
        {
            return null;
        }

        public async Task<PriceLevelModel> UpdatePriceLevelAsync(int id, PriceLevelRequest req)
        {
            return null;
        }

        public async Task<bool> DeletePriceLevelAsync(int id)
        {
            return true;
        }

        // Mengambil daftar harga barang (/api/pricing/item/{itemId})
        public async Task<List<ItemPriceModel>> GetItemPricesAsync(int itemId)
        {
            var list = await GetAsync<List<ItemPriceDto>>($"/api/pricing/item/{itemId}");
            if (list == null) return new List<ItemPriceModel>();

            return list.Select(p => new ItemPriceModel
            {
                Id = (int)p.Id,
                ItemUnitId = (int)p.ItemUnitId,
                PriceLevelId = (int)p.PriceLevelId,
                SellingPrice = p.SellingPrice,
                MinQty = p.MinQty
            }).ToList();
        }

        // Menyimpan/memperbarui harga barang (/api/pricing/update)
        public async Task<ItemPriceModel> SaveItemPriceAsync(ItemPriceRequest req)
        {
            var dto = new ItemPriceDto
            {
                ItemUnitId = req.ItemUnitId,
                PriceLevelId = req.PriceLevelId,
                SellingPrice = req.SellingPrice,
                MinQty = req.MinQty
            };

            await PostAsync<string>("/api/pricing/update", dto);
            return new ItemPriceModel
            {
                ItemUnitId = req.ItemUnitId,
                PriceLevelId = req.PriceLevelId,
                SellingPrice = req.SellingPrice,
                MinQty = req.MinQty
            };
        }

        public async Task<bool> DeleteItemPriceAsync(int id)
        {
            return true;
        }

        public async Task<List<PriceHistoryModel>> GetPriceHistoriesAsync(int? itemId = null)
        {
            var url = "/api/pricing/histories";
            if (itemId.HasValue) url += $"?itemId={itemId.Value}";

            var list = await GetAsync<List<PriceHistoryDto>>(url);
            if (list == null) return new List<PriceHistoryModel>();

            return list.Select(ph => new PriceHistoryModel
            {
                Id = (int)ph.Id,
                OldPrice = ph.OldSellingPrice,
                NewPrice = ph.NewSellingPrice,
                CreatedAt = ph.ChangedAt.ToString("yyyy-MM-dd HH:mm")
            }).ToList();
        }

        // Mengambil daftar produk katalog (/api/item)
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
