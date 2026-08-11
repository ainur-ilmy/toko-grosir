/* =========================================================================
 * MODULE   : CustomerSupplierPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Services;
using TokoGrosirDesktop.Modules.CustomerSupplier.Views;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Presenters
{
    public class CustomerSupplierPresenter : BasePresenter<ICustomerSupplierView>
    {
        private readonly CustomerSupplierApiService _apiService;

        public CustomerSupplierPresenter(ICustomerSupplierView view) : base(view)
        {
            _apiService = new CustomerSupplierApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadCustomersAsync();
            await LoadSuppliersAsync();
        }

        // Memuat data Customers dari backend API dan memperbarui tabel
        public async Task LoadCustomersAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetCustomersAsync(View.CustomerSearchKeyword);
                if (res != null)
                {
                    View.SetCustomersDataSource(res);
                }
            }, "Gagal memuat daftar pelanggan.");
        }

        // Menghapus data Customer dari database server setelah konfirmasi pengguna
        public async Task DeleteCustomerAsync(int id)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeleteCustomerAsync(id);
                if (success)
                {
                    View.ShowMessage("Pelanggan berhasil dihapus.", "Sukses", false);
                    await LoadCustomersAsync();
                }
            }, "Gagal menghapus pelanggan.");
        }

        // Memuat data Suppliers dari backend API dan memperbarui tabel
        public async Task LoadSuppliersAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.GetSuppliersAsync(View.SupplierSearchKeyword);
                if (res != null)
                {
                    View.SetSuppliersDataSource(res);
                }
            }, "Gagal memuat daftar supplier.");
        }

        // Menghapus data Supplier dari database server setelah konfirmasi pengguna
        public async Task DeleteSupplierAsync(int id)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeleteSupplierAsync(id);
                if (success)
                {
                    View.ShowMessage("Supplier berhasil dihapus.", "Sukses", false);
                    await LoadSuppliersAsync();
                }
            }, "Gagal menghapus supplier.");
        }
    }
}
