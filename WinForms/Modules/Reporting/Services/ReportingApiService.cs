/* =========================================================================
 * MODULE   : ReportingApiService
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Reporting.Models;

namespace TokoGrosirDesktop.Modules.Reporting.Services
{
    public class ReportingApiService : BaseApiService
    {
        // Fungsi pengendali logika GetSalesOverviewAsync
        public async Task<List<SalesOverviewItemModel>> GetSalesOverviewAsync(string startDate, string endDate, string groupBy = "daily")
        {
            var url = $"/api/reports/sales-overview?start_date={Uri.EscapeDataString(startDate)}&end_date={Uri.EscapeDataString(endDate)}&group_by={groupBy}";
            return await GetAsync<List<SalesOverviewItemModel>>(url);
        }

        // Fungsi pengendali logika GetProfitLossAsync
        public async Task<ProfitLossReportModel> GetProfitLossAsync(string startDate, string endDate)
        {
            var url = $"/api/reports/profit-loss?start_date={Uri.EscapeDataString(startDate)}&end_date={Uri.EscapeDataString(endDate)}";
            return await GetAsync<ProfitLossReportModel>(url);
        }

        // Fungsi pengendali logika GetAgingReportAsync
        public async Task<AgingReportModel> GetAgingReportAsync()
        {
            var url = "/api/reports/aging";
            return await GetAsync<AgingReportModel>(url);
        }

        // Fungsi pengendali logika GetStockMovementAsync
        public async Task<StockMovementReportWrapper> GetStockMovementAsync()
        {
            var url = "/api/reports/stock-movement";
            return await GetAsync<StockMovementReportWrapper>(url);
        }

        // Fungsi pengendali logika GetCashFlowAsync
        public async Task<CashFlowReportModel> GetCashFlowAsync(string startDate, string endDate)
        {
            var url = $"/api/reports/cash-flow?start_date={Uri.EscapeDataString(startDate)}&end_date={Uri.EscapeDataString(endDate)}";
            return await GetAsync<CashFlowReportModel>(url);
        }
    }
}
