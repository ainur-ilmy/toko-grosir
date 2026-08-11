/* =========================================================================
 * MODULE   : SalesPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.Sales.Services;
using TokoGrosirDesktop.Modules.Sales.Views;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.Sales.Presenters
{
    public class SalesPresenter : BasePresenter<ISalesView>
    {
        private readonly SalesApiService _apiService;

        public SalesPresenter(ISalesView view) : base(view)
        {
            _apiService = new SalesApiService();
        }

        // Fungsi pengendali logika GetPaymentMethodsAsync
        public async Task<List<PaymentMethodModel>> GetPaymentMethodsAsync()
        {
            List<PaymentMethodModel> list = null;
            await CatchAndReportAsync(async () =>
            {
                list = await _apiService.GetPaymentMethodsAsync();
            }, "Gagal memuat data master metode pembayaran.");
            return list ?? new List<PaymentMethodModel>();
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
                var data = await _apiService.GetReceivablesAsync();
                View.BindReceivables(data);
            }, "Gagal memuat data piutang pelanggan.");
        }

        // Memuat data SalesReturns dari backend API dan memperbarui tabel
        public async Task LoadSalesReturnsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var data = await _apiService.GetSalesReturnsAsync();
                View.BindSalesReturns(data);
            }, "Gagal memuat data retur penjualan.");
        }

        // Fungsi pengendali logika PayReceivableAsync
        public async Task<bool> PayReceivableAsync(int receivableId, ReceivablePaymentRequest req)
        {
            bool success = false;
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.PayReceivableAsync(receivableId, req);
                if (res != null)
                {
                    View.ShowMessage("Pembayaran / cicilan piutang pelanggan berhasil dicatat.", "Sukses", false);
                    await LoadReceivablesAsync();
                    success = true;
                }
            }, "Gagal memproses pembayaran piutang.");
            return success;
        }

        // Fungsi pengendali logika GetReceivablePaymentsAsync
        public async Task<List<SalesPaymentHistoryModel>> GetReceivablePaymentsAsync(int receivableId)
        {
            List<SalesPaymentHistoryModel> res = null;
            await CatchAndReportAsync(async () =>
            {
                res = await _apiService.GetReceivablePaymentsAsync(receivableId);
            }, "Gagal memuat riwayat pembayaran piutang.");
            return res ?? new List<SalesPaymentHistoryModel>();
        }

        // Fungsi pengendali logika PostSalesReturnAsync
        public async Task PostSalesReturnAsync(int returnId)
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.PostSalesReturnAsync(returnId);
                if (res != null)
                {
                    View.ShowMessage("Draft retur penjualan berhasil diposting. Stok gudang & piutang pelanggan telah diperbarui.", "Sukses", false);
                    await LoadSalesReturnsAsync();
                }
            }, "Gagal memposting retur penjualan.");
        }

        // Fungsi pengendali logika ReopenSalesReturnDraftAsync
        public async Task<SalesReturnModel> ReopenSalesReturnDraftAsync(int returnId)
        {
            SalesReturnModel res = null;
            await CatchAndReportAsync(async () =>
            {
                res = await _apiService.ReopenSalesReturnDraftAsync(returnId);
                if (res != null)
                {
                    View.ShowMessage("Transaksi retur penjualan berhasil direvisi kembali ke status DRAFT. Stok & piutang telah dipulihkan.", "Sukses", false);
                    await LoadSalesReturnsAsync();
                }
            }, "Gagal merevisi retur penjualan ke DRAFT.");
            return res;
        }

        // Menghapus data SalesReturn dari database server setelah konfirmasi pengguna
        public async Task DeleteSalesReturnAsync(int returnId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeleteSalesReturnAsync(returnId);
                if (success)
                {
                    View.ShowMessage("Transaksi retur penjualan berhasil dibatalkan dan dihapus. Stok & piutang telah dipulihkan.", "Sukses", false);
                    await LoadSalesReturnsAsync();
                }
            }, "Gagal menghapus retur penjualan.");
        }
    }
}
