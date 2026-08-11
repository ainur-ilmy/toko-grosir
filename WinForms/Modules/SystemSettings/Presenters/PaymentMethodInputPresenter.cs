/* =========================================================================
 * MODULE   : PaymentMethodInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SystemSettings.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Services;
using TokoGrosirDesktop.Modules.SystemSettings.Views;

namespace TokoGrosirDesktop.Modules.SystemSettings.Presenters
{
    public class PaymentMethodInputPresenter : BasePresenter<IPaymentMethodInputView>
    {
        private readonly SystemSettingsApiService _apiService;

        public PaymentMethodInputPresenter(IPaymentMethodInputView view) : base(view)
        {
            _apiService = new SystemSettingsApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.PaymentMethodId.HasValue)
            {
                View.IsEditMode = true;
                await CatchAndReportAsync(async () =>
                {
                    var pm = await _apiService.GetPaymentMethodByIdAsync(View.PaymentMethodId.Value);
                    if (pm != null)
                    {
                        View.MethodCode = pm.Code;
                        View.MethodName = pm.Name;
                        View.IsActive = pm.IsActive;
                        View.RequiresReference = pm.RequiresReference;
                    }
                }, "Gagal memuat metode pembayaran.");
            }
            else
            {
                View.IsEditMode = false;
                View.IsActive = true;
                View.RequiresReference = false;
            }
        }

        // Menyimpan data PaymentMethod baru ke database server backend
        public async Task SavePaymentMethodAsync()
        {
            string code = View.MethodCode?.Trim();
            string name = View.MethodName?.Trim();
            bool isActive = View.IsActive;
            bool requiresRef = View.RequiresReference;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Kode dan Nama Metode Pembayaran wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new PaymentMethodRequest
                {
                    Code = code,
                    Name = name,
                    IsActive = isActive,
                    RequiresReference = requiresRef
                };

                if (View.PaymentMethodId.HasValue)
                {
                    var updated = await _apiService.UpdatePaymentMethodAsync(View.PaymentMethodId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Metode pembayaran berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreatePaymentMethodAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Metode pembayaran baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan metode pembayaran.");
        }
    }
}
