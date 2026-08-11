/* =========================================================================
 * MODULE   : CustomerSupplierApiService
 * DESKRIPSI: Service API Pelanggan (Customer) & Pemasok (Supplier) yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.CustomerSupplier;
using Shared.DTOs.WholesalePricing;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Services
{
    public class CustomerSupplierApiService : BaseApiService
    {
        // Mengambil daftar pelanggan terpaginasi (/api/customer)
        public async Task<List<CustomerModel>> GetCustomersAsync(string search = null, int page = 1)
        {
            var url = $"/api/customer?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";

            var paged = await GetAsync<Shared.Common.PagedResult<CustomerDto>>(url);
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

        // Mengambil detail pelanggan berdasarkan ID
        public async Task<CustomerModel> GetCustomerByIdAsync(int id)
        {
            var dto = await GetAsync<CustomerDto>($"/api/customer/{id}");
            if (dto == null) return null;

            return new CustomerModel
            {
                Id = (int)dto.Id,
                Code = dto.Code,
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address,
                PriceLevelId = (int)(dto.PriceLevelId ?? 1),
                CreditLimit = dto.CreditLimit
            };
        }

        // Menyimpan data Customer baru
        public async Task<CustomerModel> CreateCustomerAsync(CustomerRequest req)
        {
            var dto = new CustomerDto
            {
                Code = req.Code,
                Name = req.Name,
                Phone = req.Phone,
                Address = req.Address,
                PriceLevelId = req.PriceLevelId > 0 ? req.PriceLevelId : 1,
                CreditLimit = req.CreditLimit
            };

            var res = await PostAsync<CustomerDto>("/api/customer", dto);
            if (res == null) return null;

            return new CustomerModel
            {
                Id = (int)res.Id,
                Code = res.Code,
                Name = res.Name,
                Phone = res.Phone,
                Address = res.Address,
                PriceLevelId = (int)(res.PriceLevelId ?? 1),
                CreditLimit = res.CreditLimit
            };
        }

        // Memperbarui data Customer
        public async Task<CustomerModel> UpdateCustomerAsync(int id, CustomerRequest req)
        {
            var dto = new CustomerDto
            {
                Id = id,
                Code = req.Code,
                Name = req.Name,
                Phone = req.Phone,
                Address = req.Address,
                PriceLevelId = req.PriceLevelId > 0 ? req.PriceLevelId : 1,
                CreditLimit = req.CreditLimit
            };

            var res = await PutAsync<CustomerDto>($"/api/customer/{id}", dto);
            if (res == null) return null;

            return new CustomerModel
            {
                Id = (int)res.Id,
                Code = res.Code,
                Name = res.Name,
                Phone = res.Phone,
                Address = res.Address,
                PriceLevelId = (int)(res.PriceLevelId ?? 1),
                CreditLimit = res.CreditLimit
            };
        }

        // Menghapus data Customer
        public async Task<bool> DeleteCustomerAsync(int id)
        {
            await DeleteAsync<object>($"/api/customer/{id}");
            return true;
        }

        // Mengambil daftar supplier terpaginasi (/api/supplier)
        public async Task<List<SupplierModel>> GetSuppliersAsync(string search = null, int page = 1)
        {
            var url = $"/api/supplier?page={page}&pageSize=100";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";

            var paged = await GetAsync<Shared.Common.PagedResult<SupplierDto>>(url);
            if (paged?.Items == null) return new List<SupplierModel>();

            return paged.Items.Select(s => new SupplierModel
            {
                Id = (int)s.Id,
                Code = s.Code,
                Name = s.Name,
                Phone = s.Phone,
                Address = s.Address,
                ContactPerson = s.ContactPerson
            }).ToList();
        }

        // Mengambil detail supplier berdasarkan ID
        public async Task<SupplierModel> GetSupplierByIdAsync(int id)
        {
            var dto = await GetAsync<SupplierDto>($"/api/supplier/{id}");
            if (dto == null) return null;

            return new SupplierModel
            {
                Id = (int)dto.Id,
                Code = dto.Code,
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address,
                ContactPerson = dto.ContactPerson
            };
        }

        // Menyimpan data Supplier baru
        public async Task<SupplierModel> CreateSupplierAsync(SupplierRequest req)
        {
            var dto = new SupplierDto
            {
                Code = req.Code,
                Name = req.Name,
                Phone = req.Phone,
                Address = req.Address,
                ContactPerson = req.ContactPerson
            };

            var res = await PostAsync<SupplierDto>("/api/supplier", dto);
            if (res == null) return null;

            return new SupplierModel
            {
                Id = (int)res.Id,
                Code = res.Code,
                Name = res.Name,
                Phone = res.Phone,
                Address = res.Address,
                ContactPerson = res.ContactPerson
            };
        }

        // Memperbarui data Supplier
        public async Task<SupplierModel> UpdateSupplierAsync(int id, SupplierRequest req)
        {
            var dto = new SupplierDto
            {
                Id = id,
                Code = req.Code,
                Name = req.Name,
                Phone = req.Phone,
                Address = req.Address,
                ContactPerson = req.ContactPerson
            };

            var res = await PutAsync<SupplierDto>($"/api/supplier/{id}", dto);
            if (res == null) return null;

            return new SupplierModel
            {
                Id = (int)res.Id,
                Code = res.Code,
                Name = res.Name,
                Phone = res.Phone,
                Address = res.Address,
                ContactPerson = res.ContactPerson
            };
        }

        // Menghapus data Supplier
        public async Task<bool> DeleteSupplierAsync(int id)
        {
            await DeleteAsync<object>($"/api/supplier/{id}");
            return true;
        }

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
    }
}
