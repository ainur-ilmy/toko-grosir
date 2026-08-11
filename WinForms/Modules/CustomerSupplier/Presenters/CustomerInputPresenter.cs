/* =========================================================================
 * MODULE   : CustomerInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.CustomerSupplier.Services;
using TokoGrosirDesktop.Modules.CustomerSupplier.Views;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Presenters
{
    public class CustomerInputPresenter : BasePresenter<ICustomerInputView>
    {
        private readonly CustomerSupplierApiService _apiService;

        public CustomerInputPresenter(ICustomerInputView view) : base(view)
        {
            _apiService = new CustomerSupplierApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var levels = await _apiService.GetPriceLevelsAsync();
                View.SetPriceLevelsDataSource(levels);

                if (View.CustomerId.HasValue)
                {
                    View.IsEditMode = true;
                    var c = await _apiService.GetCustomerByIdAsync(View.CustomerId.Value);
                    if (c != null)
                    {
                        View.CustomerCode = c.Code;
                        View.CustomerName = c.Name;
                        View.Phone = c.Phone;
                        View.Address = c.Address;
                        View.SelectedPriceLevelId = c.PriceLevelId;
                        View.CreditLimit = c.CreditLimit;
                        View.CreditTermDays = c.CreditTermDays;
                    }
                }
                else
                {
                    View.IsEditMode = false;
                    View.CreditLimit = 1000000;
                    View.CreditTermDays = 30;
                }
            }, "Gagal inisialisasi form pelanggan.");
        }

        // Menyimpan data Customer baru ke database server backend
        public async Task SaveCustomerAsync()
        {
            string code = View.CustomerCode?.Trim();
            string name = View.CustomerName?.Trim();
            string phone = View.Phone?.Trim();
            string address = View.Address?.Trim();
            int priceLevelId = View.SelectedPriceLevelId;
            decimal creditLimit = View.CreditLimit;
            int creditTermDays = View.CreditTermDays;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Kode dan Nama Pelanggan wajib diisi.", "Peringatan", false);
                return;
            }

            if (priceLevelId <= 0)
            {
                View.ShowMessage("Level Harga Pelanggan wajib dipilih.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new CustomerRequest
                {
                    Code = code,
                    Name = name,
                    Phone = phone,
                    Address = address,
                    PriceLevelId = priceLevelId,
                    CreditLimit = creditLimit,
                    CreditTermDays = creditTermDays
                };

                if (View.CustomerId.HasValue)
                {
                    var updated = await _apiService.UpdateCustomerAsync(View.CustomerId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Data pelanggan berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateCustomerAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Pelanggan baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan data pelanggan.");
        }

        // Menghapus data Customer dari database server setelah konfirmasi pengguna
        public async Task DeleteCustomerAsync()
        {
            if (!View.CustomerId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteCustomerAsync(View.CustomerId.Value);
                View.ShowMessage("Data pelanggan berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus pelanggan.");
        }
    }
}
