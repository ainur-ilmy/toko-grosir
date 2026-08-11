/* =========================================================================
 * MODULE   : PayableInputPresenter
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
    public class PayableInputPresenter : BasePresenter<IPayableInputView>
    {
        private readonly PurchasingApiService _apiService;

        public PayableInputPresenter(IPayableInputView view) : base(view)
        {
            _apiService = new PurchasingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var methods = await _apiService.GetPaymentMethodsAsync();
                View.SetPaymentMethodsDataSource(methods);
            }, "Gagal inisialisasi metode pembayaran.");
        }

        // Fungsi pengendali logika ProcessPaymentAsync
        public async Task ProcessPaymentAsync()
        {
            decimal amount = View.PayAmount;
            int methodId = View.SelectedPaymentMethodId > 0 ? View.SelectedPaymentMethodId : 1;
            string method = View.PaymentMethod;
            string notes = View.Notes?.Trim();

            if (amount <= 0)
            {
                View.ShowMessage("Nominal pembayaran harus lebih dari 0.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new PayablePaymentRequest
                {
                    PurchaseId = View.PayableId,
                    PaidAt = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    AmountPaid = amount,
                    Amount = amount,
                    PaymentMethodId = methodId,
                    PaymentMethod = method,
                    Notes = notes
                };

                bool success = await _apiService.PayPayableAsync(View.PayableId, req);
                if (success)
                {
                    View.ShowMessage("Pembayaran utang berhasil diproses.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal memproses pembayaran utang.");
        }
    }
}
