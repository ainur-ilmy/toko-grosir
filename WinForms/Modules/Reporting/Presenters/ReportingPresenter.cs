/* =========================================================================
 * MODULE   : ReportingPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Reporting.Services;
using TokoGrosirDesktop.Modules.Reporting.Views;

namespace TokoGrosirDesktop.Modules.Reporting.Presenters
{
    public class ReportingPresenter : BasePresenter<IReportingView>
    {
        private readonly ReportingApiService _apiService;

        public ReportingPresenter(IReportingView view) : base(view)
        {
            _apiService = new ReportingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadAllReportsAsync();
        }

        // Memuat data AllReports dari backend API dan memperbarui tabel
        public async Task LoadAllReportsAsync()
        {
            string start = View.StartDate;
            string end = View.EndDate;

            await CatchAndReportAsync(async () =>
            {
                var salesOverview = await _apiService.GetSalesOverviewAsync(start, end);
                if (salesOverview != null) View.SetSalesOverview(salesOverview);

                var pl = await _apiService.GetProfitLossAsync(start, end);
                if (pl != null) View.SetProfitLossSummary(pl);

                var aging = await _apiService.GetAgingReportAsync();
                if (aging != null)
                {
                    if (aging.Receivables != null) View.SetReceivableAgingList(aging.Receivables);
                    if (aging.Payables != null) View.SetPayableAgingList(aging.Payables);
                }

                var movements = await _apiService.GetStockMovementAsync();
                if (movements != null && movements.FastMoving != null)
                {
                    View.SetItemMovementsDataSource(movements.FastMoving);
                }

                var cf = await _apiService.GetCashFlowAsync(start, end);
                if (cf != null) View.SetCashFlowSummary(cf);
            }, "Gagal memuat laporan eksekutif & analitik.");
        }
    }
}
