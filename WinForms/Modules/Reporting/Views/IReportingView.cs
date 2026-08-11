/* =========================================================================
 * MODULE   : IReportingView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Reporting.Models;

namespace TokoGrosirDesktop.Modules.Reporting.Views
{
    public interface IReportingView : IView
    {
        string StartDate { get; }
        string EndDate { get; }

        void SetSalesOverview(List<SalesOverviewItemModel> salesList);
        void SetSalesSummary(SalesReportSummaryModel sales);
        void SetProfitLossSummary(ProfitLossReportModel pl);
        void SetReceivableAging(AgingReportModel aging);
        void SetReceivableAgingList(List<AgingItemModel> list);
        void SetPayableAging(AgingReportModel aging);
        void SetPayableAgingList(List<AgingItemModel> list);
        void SetItemMovementsDataSource(List<ItemMovementReportModel> movements);
        void SetCashFlowSummary(CashFlowReportModel cashFlow);
    }
}
