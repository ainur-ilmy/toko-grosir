/* =========================================================================
 * MODULE   : MasterKategoriSatuanApiService
 * DESKRIPSI: Service API Master Kategori & Satuan Unit yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.MasterKategoriSatuan;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Services
{
    public class MasterKategoriSatuanApiService : BaseApiService
    {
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

        // Mengambil detail kategori berdasarkan ID (/api/category/{id})
        public async Task<CategoryModel> GetCategoryByIdAsync(int id)
        {
            var dto = await GetAsync<CategoryDto>($"/api/category/{id}");
            if (dto == null) return null;

            return new CategoryModel
            {
                Id = (int)dto.Id,
                Code = dto.Code,
                Name = dto.Name,
                Description = dto.Description
            };
        }

        // Menyimpan data Category baru
        public async Task<CategoryModel> CreateCategoryAsync(CategoryRequest req)
        {
            var dto = new CategoryDto { Code = req.Code, Name = req.Name, Description = req.Description };
            var res = await PostAsync<CategoryDto>("/api/category", dto);
            if (res == null) return null;

            return new CategoryModel { Id = (int)res.Id, Code = res.Code, Name = res.Name, Description = res.Description };
        }

        // Memperbarui data Category
        public async Task<CategoryModel> UpdateCategoryAsync(int id, CategoryRequest req)
        {
            var dto = new CategoryDto { Id = id, Code = req.Code, Name = req.Name, Description = req.Description };
            var res = await PutAsync<CategoryDto>($"/api/category/{id}", dto);
            if (res == null) return null;

            return new CategoryModel { Id = (int)res.Id, Code = res.Code, Name = res.Name, Description = res.Description };
        }

        // Menghapus data Category
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            await DeleteAsync<object>($"/api/category/{id}");
            return true;
        }

        // Mengambil daftar unit satuan (/api/unit)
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

        // Mengambil detail unit berdasarkan ID (/api/unit/{id})
        public async Task<UnitModel> GetUnitByIdAsync(int id)
        {
            var dto = await GetAsync<UnitDto>($"/api/unit/{id}");
            if (dto == null) return null;

            return new UnitModel
            {
                Id = (int)dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
        }

        // Menyimpan data Unit baru
        public async Task<UnitModel> CreateUnitAsync(UnitRequest req)
        {
            var dto = new UnitDto { Name = req.Name, Description = req.Description };
            var res = await PostAsync<UnitDto>("/api/unit", dto);
            if (res == null) return null;

            return new UnitModel { Id = (int)res.Id, Name = res.Name, Description = res.Description };
        }

        // Memperbarui data Unit
        public async Task<UnitModel> UpdateUnitAsync(int id, UnitRequest req)
        {
            var dto = new UnitDto { Id = id, Name = req.Name, Description = req.Description };
            var res = await PutAsync<UnitDto>($"/api/unit/{id}", dto);
            if (res == null) return null;

            return new UnitModel { Id = (int)res.Id, Name = res.Name, Description = res.Description };
        }

        // Menghapus data Unit
        public async Task<bool> DeleteUnitAsync(int id)
        {
            await DeleteAsync<object>($"/api/unit/{id}");
            return true;
        }
    }
}
