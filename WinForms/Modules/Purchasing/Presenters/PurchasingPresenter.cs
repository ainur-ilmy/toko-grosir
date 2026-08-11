/* =========================================================================
 * MODULE   : PurchasingPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Services;
using TokoGrosirDesktop.Modules.Purchasing.Views;

namespace TokoGrosirDesktop.Modules.Purchasing.Presenters
{
    public class PurchasingPresenter : BasePresenter<IPurchasingView>
    {
        private readonly PurchasingApiService _apiService;

        public PurchasingPresenter(IPurchasingView view) : base(view)
        {
            _apiService = new PurchasingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadPurchaseOrdersAsync();
            await LoadPayablesAsync();
            await LoadPurchaseReturnsAsync();
        }

        // Memuat data PurchaseOrders dari backend API dan memperbarui tabel
        public async Task LoadPurchaseOrdersAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetPurchaseOrdersAsync(View.PoSearchKeyword);
                if (res != null)
                {
                    View.SetPurchaseOrdersDataSource(res);
                }
            }, "Gagal memuat daftar Purchase Order.");
        }

        // Fungsi pengendali logika ReceivePurchaseOrderAsync
        public async Task ReceivePurchaseOrderAsync(int poId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.ReceivePurchaseOrderAsync(poId);
                if (success)
                {
                    View.ShowMessage("Penerimaan barang PO berhasil diposting.", "Sukses", false);
                    await LoadPurchaseOrdersAsync();
                }
            }, "Gagal memproses penerimaan barang PO.");
        }

        // Menghapus data PurchaseOrder dari database server setelah konfirmasi pengguna
        public async Task DeletePurchaseOrderAsync(int poId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeletePurchaseOrderAsync(poId);
                if (success)
                {
                    View.ShowMessage("Draft Purchase Order berhasil dihapus.", "Sukses", false);
                    await LoadPurchaseOrdersAsync();
                }
            }, "Gagal menghapus Purchase Order.");
        }

        // Memuat data Payables dari backend API dan memperbarui tabel
        public async Task LoadPayablesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetPayablesAsync(View.PayableSearchKeyword);
                if (res != null)
                {
                    View.SetPayablesDataSource(res);
                }
            }, "Gagal memuat daftar utang usaha.");
        }

        // Memuat data PurchaseReturns dari backend API dan memperbarui tabel
        public async Task LoadPurchaseReturnsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetPurchaseReturnsAsync(View.ReturnSearchKeyword);
                if (res != null)
                {
                    View.SetPurchaseReturnsDataSource(res);
                }
            }, "Gagal memuat daftar retur pembelian.");
        }

        // Menghapus data PurchaseReturn dari database server setelah konfirmasi pengguna
        public async Task DeletePurchaseReturnAsync(int returnId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeletePurchaseReturnAsync(returnId);
                if (success)
                {
                    View.ShowMessage("Transaksi retur pembelian berhasil dibatalkan dan dihapus. Stok & utang usaha telah dipulihkan.", "Sukses", false);
                    await LoadPurchaseReturnsAsync();
                }
            }, "Gagal menghapus retur pembelian.");
        }

        // Fungsi pengendali logika PostPurchaseReturnAsync
        public async Task PostPurchaseReturnAsync(int returnId)
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.PostPurchaseReturnAsync(returnId);
                if (res != null)
                {
                    View.ShowMessage("Draft retur pembelian berhasil diposting. Stok gudang & utang supplier telah diperbarui.", "Sukses", false);
                    await LoadPurchaseReturnsAsync();
                }
            }, "Gagal memposting retur pembelian.");
        }

        // Fungsi pengendali logika ReopenPurchaseReturnDraftAsync
        public async Task<PurchaseReturnModel> ReopenPurchaseReturnDraftAsync(int returnId)
        {
            PurchaseReturnModel res = null;
            await CatchAndReportAsync(async () =>
            {
                res = await _apiService.ReopenPurchaseReturnDraftAsync(returnId);
                if (res != null)
                {
                    View.ShowMessage("Transaksi retur berhasil direvisi kembali ke status DRAFT. Stok gudang & utang supplier telah dipulihkan.", "Sukses", false);
                    await LoadPurchaseReturnsAsync();
                }
            }, "Gagal merevisi retur ke DRAFT.");
            return res;
        }
    }
}
