/* =========================================================================
 * MODULE   : SalesReturnInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SalesCredit.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Services;
using TokoGrosirDesktop.Modules.SalesCredit.Views;

namespace TokoGrosirDesktop.Modules.SalesCredit.Presenters
{
    public class SalesReturnInputPresenter : BasePresenter<ISalesReturnInputView>
    {
        private readonly SalesCreditApiService _apiService;

        public SalesReturnInputPresenter(ISalesReturnInputView view) : base(view)
        {
            _apiService = new SalesCreditApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var transactions = await _apiService.GetPosTransactionsAsync();
                View.SetTransactionsDataSource(transactions);

                var items = await _apiService.GetItemsAsync();
                View.SetItemsMaster(items);

                var units = await _apiService.GetUnitsAsync();
                View.SetUnitsMaster(units);
            }, "Gagal inisialisasi form retur penjualan.");
        }

        // Menyimpan data Return baru ke database server backend
        public async Task SaveReturnAsync()
        {
            int txId = View.SelectedTransactionId;
            string refundType = View.RefundType;
            var items = View.ReturnItems;
            string notes = View.Notes?.Trim();

            if (txId <= 0)
            {
                View.ShowMessage("Transaksi / Nota penjualan rujukan wajib dipilih.", "Peringatan", false);
                return;
            }

            if (items == null || items.Count == 0)
            {
                View.ShowMessage("Minimal harus ada 1 barang yang diretur oleh pelanggan.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new SalesReturnRequest
                {
                    TransactionId = txId,
                    RefundType = refundType,
                    Notes = notes,
                    Items = items
                };

                var res = await _apiService.CreateSalesReturnAsync(req);
                if (res != null)
                {
                    View.ShowMessage($"Retur penjualan '{res.ReturnNo}' BERHASIL diproses.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal memproses retur penjualan.");
        }
    }
}
