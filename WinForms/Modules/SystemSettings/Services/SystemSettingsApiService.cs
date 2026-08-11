/* =========================================================================
 * MODULE   : SystemSettingsApiService
 * DESKRIPSI: Service API Pengaturan Sistem Toko yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.Pos;
using Shared.DTOs.SystemSettings;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.SystemSettings.Services
{
    public class SystemSettingsApiService : BaseApiService
    {
        // Mengambil profil dan informasi toko (/api/setting)
        public async Task<StoreProfileModel> GetStoreProfileAsync()
        {
            var settings = await GetAsync<List<SettingDto>>("/api/setting");
            var model = new StoreProfileModel();

            if (settings != null)
            {
                var dict = settings.ToDictionary(s => s.Key, s => s.Value);
                model.StoreName = dict.GetValueOrDefault("store_name", "TOKO GROSIR REZEKI");
                model.Address = dict.GetValueOrDefault("store_address", "Jl. Pasar Grosir No. 88");
                model.Phone = dict.GetValueOrDefault("store_phone", "081234567890");
                model.ReceiptFooter = dict.GetValueOrDefault("receipt_footer", "Terima Kasih!");
            }

            return model;
        }

        // Memperbarui profil toko
        public async Task<StoreProfileModel> UpdateStoreProfileAsync(StoreProfileModel profile)
        {
            await PostAsync<string>("/api/setting", new SettingDto { Key = "store_name", Value = profile.StoreName });
            await PostAsync<string>("/api/setting", new SettingDto { Key = "store_address", Value = profile.Address });
            await PostAsync<string>("/api/setting", new SettingDto { Key = "store_phone", Value = profile.Phone });
            await PostAsync<string>("/api/setting", new SettingDto { Key = "receipt_footer", Value = profile.ReceiptFooter });

            return profile;
        }

        // Mengambil metode pembayaran kasir (/api/pos/payment-methods)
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

        public async Task<PaymentMethodModel> GetPaymentMethodByIdAsync(int id)
        {
            var methods = await GetPaymentMethodsAsync();
            return methods.FirstOrDefault(pm => pm.Id == id);
        }

        public async Task<PaymentMethodModel> CreatePaymentMethodAsync(PaymentMethodRequest req)
        {
            return null;
        }

        public async Task<PaymentMethodModel> UpdatePaymentMethodAsync(int id, PaymentMethodRequest req)
        {
            return null;
        }

        public async Task<bool> DeletePaymentMethodAsync(int id)
        {
            return true;
        }

        public async Task<List<BackupItemModel>> GetBackupsAsync()
        {
            return new List<BackupItemModel>();
        }

        public async Task<BackupItemModel> CreateBackupAsync()
        {
            return null;
        }
    }
}
