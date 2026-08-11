/* =========================================================================
 * MODULE   : SalesCreditPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SalesCredit.Services;
using TokoGrosirDesktop.Modules.SalesCredit.Views;

namespace TokoGrosirDesktop.Modules.SalesCredit.Presenters
{
    public class SalesCreditPresenter : BasePresenter<ISalesCreditView>
    {
        private readonly SalesCreditApiService _apiService;

        public SalesCreditPresenter(ISalesCreditView view) : base(view)
        {
            _apiService = new SalesCreditApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadReceivablesAsync();
            await LoadSalesReturnsAsync();
        }

        // Memuat data Receivables dari backend API dan memperbarui tabel
        public async Task LoadReceivablesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetReceivablesAsync(View.ReceivableSearchKeyword);
                if (res != null)
                {
                    View.SetReceivablesDataSource(res);
                }
            }, "Gagal memuat daftar piutang pelanggan.");
        }

        // Memuat data SalesReturns dari backend API dan memperbarui tabel
        public async Task LoadSalesReturnsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetSalesReturnsAsync(View.ReturnSearchKeyword);
                if (res != null)
                {
                    View.SetSalesReturnsDataSource(res);
                }
            }, "Gagal memuat daftar retur penjualan.");
        }
    }
}
