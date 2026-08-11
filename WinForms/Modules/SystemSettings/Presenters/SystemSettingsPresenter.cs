/* =========================================================================
 * MODULE   : SystemSettingsPresenter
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
    public class SystemSettingsPresenter : BasePresenter<ISystemSettingsView>
    {
        private readonly SystemSettingsApiService _apiService;

        public SystemSettingsPresenter(ISystemSettingsView view) : base(view)
        {
            _apiService = new SystemSettingsApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadStoreProfileAsync();
            await LoadPaymentMethodsAsync();
            await LoadBackupsAsync();
        }

        // Memuat data StoreProfile dari backend API dan memperbarui tabel
        public async Task LoadStoreProfileAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var profile = await _apiService.GetStoreProfileAsync();
                if (profile != null)
                {
                    View.StoreName = profile.StoreName;
                    View.StoreAddress = profile.Address;
                    View.StorePhone = profile.Phone;
                    View.ReceiptFooter = profile.ReceiptFooter;
                }
            }, "Gagal memuat profil toko.");
        }

        // Menyimpan data Profile baru ke database server backend
        public async Task SaveStoreProfileAsync()
        {
            string name = View.StoreName?.Trim();
            string address = View.StoreAddress?.Trim();
            string phone = View.StorePhone?.Trim();
            string footer = View.ReceiptFooter?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Nama Toko wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var profile = new StoreProfileModel
                {
                    StoreName = name,
                    Address = address,
                    Phone = phone,
                    ReceiptFooter = footer
                };

                var res = await _apiService.UpdateStoreProfileAsync(profile);
                if (res != null)
                {
                    View.ShowMessage("Profil toko berhasil diperbarui.", "Sukses", false);
                }
            }, "Gagal menyimpan profil toko.");
        }

        // Memuat data PaymentMethods dari backend API dan memperbarui tabel
        public async Task LoadPaymentMethodsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var methods = await _apiService.GetPaymentMethodsAsync();
                View.SetPaymentMethodsDataSource(methods);
            }, "Gagal memuat metode pembayaran.");
        }

        // Menghapus data PaymentMethod dari database server setelah konfirmasi pengguna
        public async Task DeletePaymentMethodAsync(int id)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeletePaymentMethodAsync(id);
                if (success)
                {
                    View.ShowMessage("Metode pembayaran berhasil dihapus.", "Sukses", false);
                    await LoadPaymentMethodsAsync();
                }
            }, "Gagal menghapus metode pembayaran.");
        }

        // Memuat data Backups dari backend API dan memperbarui tabel
        public async Task LoadBackupsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var list = await _apiService.GetBackupsAsync();
                View.SetBackupsDataSource(list);
            }, "Gagal memuat riwayat backup database.");
        }

        // Menyimpan data Backup baru ke database server backend
        public async Task CreateBackupAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var res = await _apiService.CreateBackupAsync();
                if (res != null)
                {
                    View.ShowMessage($"Backup database '{res.FileName}' berhasil dibuat.", "Sukses", false);
                    await LoadBackupsAsync();
                }
            }, "Gagal membuat backup database.");
        }
    }
}
