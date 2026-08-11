/* =========================================================================
 * MODULE   : SalesCreditApiService
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Services
{
    public class SalesCreditApiService : BaseApiService
    {
        // Fungsi pengendali logika GetReceivablesAsync
        public async Task<List<CustomerReceivableModel>> GetReceivablesAsync(string search = null, int page = 1)
        {
            var url = $"/api/receivables?page={page}";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";
            return await GetAsync<List<CustomerReceivableModel>>(url);
        }

        // Fungsi pengendali logika PayReceivableAsync
        public async Task<bool> PayReceivableAsync(int receivableId, ReceivablePaymentRequest req)
        {
            try
            {
                await PostAsync<object>($"/api/receivables/{receivableId}/pay", req);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Fungsi pengendali logika GetSalesReturnsAsync
        public async Task<List<SalesReturnModel>> GetSalesReturnsAsync(string search = null, int page = 1)
        {
            var url = $"/api/sales-returns?page={page}";
            if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";
            return await GetAsync<List<SalesReturnModel>>(url);
        }

        // Menyimpan data SalesReturn baru ke database server backend
        public async Task<SalesReturnModel> CreateSalesReturnAsync(SalesReturnRequest req)
        {
            return await PostAsync<SalesReturnModel>("/api/sales-returns", req);
        }

        // Fungsi pengendali logika GetPosTransactionsAsync
        public async Task<List<PosTransactionModel>> GetPosTransactionsAsync()
        {
            return await GetAsync<List<PosTransactionModel>>("/api/sales") ?? new List<PosTransactionModel>();
        }

        // Fungsi pengendali logika GetPaymentMethodsAsync
        public async Task<List<PaymentMethodModel>> GetPaymentMethodsAsync()
        {
            return await GetAsync<List<PaymentMethodModel>>("/api/payment-methods") ?? new List<PaymentMethodModel>();
        }

        // Fungsi pengendali logika GetItemsAsync
        public async Task<List<ItemModel>> GetItemsAsync()
        {
            return await GetAsync<List<ItemModel>>("/api/items") ?? new List<ItemModel>();
        }

        // Fungsi pengendali logika GetUnitsAsync
        public async Task<List<UnitModel>> GetUnitsAsync()
        {
            return await GetAsync<List<UnitModel>>("/api/units") ?? new List<UnitModel>();
        }
    }
}
