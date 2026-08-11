/* =========================================================================
 * MODULE   : ItemApiService
 * DESKRIPSI: Service API Master Produk Katalog yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.MasterBarang;
using Shared.DTOs.MasterKategoriSatuan;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Services
{
    public class ItemApiService : BaseApiService
    {
        // Mengambil daftar katalog produk terpaginasi (/api/item)
        public async Task<List<ItemModel>> GetItemsAsync(string search = null, int? categoryId = null, int page = 1)
        {
            var url = $"/api/item?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";
            if (categoryId.HasValue) url += $"&categoryId={categoryId.Value}";

            var paged = await GetAsync<Shared.Common.PagedResult<ItemDto>>(url);
            if (paged?.Items == null) return new List<ItemModel>();

            return paged.Items.Select(i => new ItemModel
            {
                Id = (int)i.Id,
                Code = i.Code,
                Name = i.Name,
                CategoryId = (int)(i.CategoryId ?? 0),
                JsonCategoryName = i.CategoryName,
                Category = new CategoryModel { Id = (int)(i.CategoryId ?? 0), Name = i.CategoryName },
                ItemUnits = i.ItemUnits?.Select(u => new ItemUnitModel
                {
                    Id = (int)u.Id,
                    ItemId = (int)u.ItemId,
                    UnitId = (int)u.UnitId,
                    UnitName = u.UnitName,
                    ConversionValue = u.ConversionValue,
                    IsBaseUnit = u.IsBaseUnit,
                    MinStock = u.MinStock,
                    MaxStock = u.MaxStock,
                    Barcodes = u.Barcodes?.Select(b => new ItemUnitBarcodeModel
                    {
                        Id = (int)b.Id,
                        ItemUnitId = (int)b.ItemUnitId,
                        Barcode = b.Barcode,
                        IsMain = b.IsMain
                    }).ToList() ?? new List<ItemUnitBarcodeModel>()
                }).ToList() ?? new List<ItemUnitModel>()
            }).ToList();
        }

        // Mengambil detail produk katalog berdasarkan ID (/api/item/{id})
        public async Task<ItemModel> GetItemByIdAsync(int id)
        {
            var dto = await GetAsync<ItemDto>($"/api/item/{id}");
            if (dto == null) return null;

            return new ItemModel
            {
                Id = (int)dto.Id,
                Code = dto.Code,
                Name = dto.Name,
                CategoryId = (int)(dto.CategoryId ?? 0),
                JsonCategoryName = dto.CategoryName,
                Category = new CategoryModel { Id = (int)(dto.CategoryId ?? 0), Name = dto.CategoryName },
                ItemUnits = dto.ItemUnits?.Select(u => new ItemUnitModel
                {
                    Id = (int)u.Id,
                    ItemId = (int)u.ItemId,
                    UnitId = (int)u.UnitId,
                    UnitName = u.UnitName,
                    ConversionValue = u.ConversionValue,
                    IsBaseUnit = u.IsBaseUnit,
                    MinStock = u.MinStock,
                    MaxStock = u.MaxStock,
                    Barcodes = u.Barcodes?.Select(b => new ItemUnitBarcodeModel
                    {
                        Id = (int)b.Id,
                        ItemUnitId = (int)b.ItemUnitId,
                        Barcode = b.Barcode,
                        IsMain = b.IsMain
                    }).ToList() ?? new List<ItemUnitBarcodeModel>()
                }).ToList() ?? new List<ItemUnitModel>()
            };
        }

        // Membuat barang baru
        public async Task<ItemModel> CreateItemAsync(ItemCrudRequest req)
        {
            return await PostAsync<ItemModel>("/api/item", req);
        }

        // Memperbarui data barang
        public async Task<ItemModel> UpdateItemAsync(int id, ItemCrudRequest req)
        {
            return await PutAsync<ItemModel>($"/api/item/{id}", req);
        }

        // Menghapus data barang
        public async Task<bool> DeleteItemAsync(int id)
        {
            await DeleteAsync<object>($"/api/item/{id}");
            return true;
        }

        // Mengambil daftar kategori (/api/category)
        public async Task<List<CategoryModel>> GetCategoriesAsync()
        {
            var list = await GetAsync<List<CategoryDto>>("/api/category");
            if (list == null) return new List<CategoryModel>();

            return list.Select(c => new CategoryModel
            {
                Id = (int)c.Id,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }

        // Mengambil daftar satuan unit (/api/unit)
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
    }
}
