/* =========================================================================
 * MODULE   : SalesApiService
 * DESKRIPSI: Service API Penjualan & Piutang Pelanggan yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.Pos;
using Shared.DTOs.Sales;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.Sales.Services
{
    public class SalesApiService : BaseApiService
    {
        // Mengambil daftar metode pembayaran kasir (/api/pos/payment-methods)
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

        // Mengambil daftar tagihan piutang pelanggan (/api/sale/receivables)
        public async Task<List<CustomerReceivableModel>> GetReceivablesAsync()
        {
            var paged = await GetAsync<Shared.Common.PagedResult<CustomerReceivableDto>>("/api/sale/receivables?pageSize=500");
            if (paged?.Items == null) return new List<CustomerReceivableModel>();

            return paged.Items.Select(r => new CustomerReceivableModel
            {
                Id = (int)r.Id,
                CustomerId = (int)r.CustomerId,
                Customer = new CustomerSimpleModel { Id = (int)r.CustomerId, Name = r.CustomerName },
                Sale = new SaleSimpleModel { Id = (int)r.SaleId, InvoiceNumber = r.InvoiceNumber },
                SaleId = (int)r.SaleId,
                TotalAmount = r.TotalAmount,
                RemainingAmount = r.RemainingAmount,
                DueDate = r.DueDate.ToString("yyyy-MM-dd"),
                Status = r.Status
            }).ToList();
        }

        // Pembayaran cicilan piutang pelanggan (/api/sale/receivables/pay)
        public async Task<CustomerReceivableModel> PayReceivableAsync(int receivableId, ReceivablePaymentRequest req)
        {
            var dto = new ReceivablePaymentDto
            {
                ReceivableId = receivableId,
                AmountPaid = req.Amount,
                PaymentMethodId = req.PaymentMethodId > 0 ? req.PaymentMethodId : 1,
                Notes = req.Notes
            };

            await PostAsync<string>("/api/sale/receivables/pay", dto);
            return new CustomerReceivableModel { Id = receivableId };
        }

        public async Task<List<SalesPaymentHistoryModel>> GetReceivablePaymentsAsync(int receivableId)
        {
            return new List<SalesPaymentHistoryModel>();
        }

        public async Task<List<SalesReturnModel>> GetSalesReturnsAsync()
        {
            return new List<SalesReturnModel>();
        }

        public async Task<SalesReturnModel> CreateSalesReturnAsync(SalesReturnRequest req)
        {
            return null;
        }

        public async Task<SalesReturnModel> UpdateSalesReturnAsync(int returnId, SalesReturnRequest req)
        {
            return null;
        }

        public async Task<SalesReturnModel> PostSalesReturnAsync(int returnId)
        {
            return null;
        }

        public async Task<SalesReturnModel> ReopenSalesReturnDraftAsync(int returnId)
        {
            return null;
        }

        public async Task<bool> DeleteSalesReturnAsync(int returnId)
        {
            return true;
        }

        // Mengambil daftar riwayat faktur penjualan (/api/sale)
        public async Task<List<SaleSimpleModel>> GetPostedSalesAsync()
        {
            var paged = await GetAsync<Shared.Common.PagedResult<SaleDto>>("/api/sale?pageSize=500");
            if (paged?.Items == null) return new List<SaleSimpleModel>();

            return paged.Items.Select(s => new SaleSimpleModel
            {
                Id = (int)s.Id,
                InvoiceNumber = s.InvoiceNumber,
                SaleNumber = s.InvoiceNumber,
                GrandTotal = s.GrandTotal
            }).ToList();
        }
    }
}
