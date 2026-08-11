/* =========================================================================
 * MODULE   : ReceivablePaymentInputPresenter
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
    public class ReceivablePaymentInputPresenter : BasePresenter<IReceivablePaymentInputView>
    {
        private readonly SalesCreditApiService _apiService;

        public ReceivablePaymentInputPresenter(IReceivablePaymentInputView view) : base(view)
        {
            _apiService = new SalesCreditApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var methods = await _apiService.GetPaymentMethodsAsync();
                View.SetPaymentMethodsDataSource(methods);
            }, "Gagal inisialisasi pembayaran piutang.");
        }

        // Fungsi pengendali logika ProcessPaymentAsync
        public async Task ProcessPaymentAsync()
        {
            decimal amount = View.PayAmount;
            int methodId = View.SelectedPaymentMethodId;
            string notes = View.Notes?.Trim();

            if (amount <= 0)
            {
                View.ShowMessage("Nominal pembayaran piutang harus lebih dari 0.", "Peringatan", false);
                return;
            }

            if (methodId <= 0)
            {
                View.ShowMessage("Metode pembayaran wajib dipilih.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new ReceivablePaymentRequest
                {
                    Amount = amount,
                    PaymentMethodId = methodId,
                    Notes = notes
                };

                bool success = await _apiService.PayReceivableAsync(View.ReceivableId, req);
                if (success)
                {
                    View.ShowMessage("Pembayaran piutang pelanggan BERHASIL diproses.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal memproses pembayaran piutang pelanggan.");
        }
    }
}
