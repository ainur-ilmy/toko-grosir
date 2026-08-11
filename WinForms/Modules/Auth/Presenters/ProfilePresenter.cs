/* =========================================================================
 * MODULE   : ProfilePresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Core.Session;
using TokoGrosirDesktop.Modules.Auth.Services;
using TokoGrosirDesktop.Modules.Auth.Views;

namespace TokoGrosirDesktop.Modules.Auth.Presenters
{
    public class ProfilePresenter : BasePresenter<IProfileView>
    {
        private readonly AuthApiService _apiService;

        public ProfilePresenter(IProfileView view) : base(view)
        {
            _apiService = new AuthApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            View.Username = SessionManager.Username;
            View.DisplayName = SessionManager.Name;
            View.Role = SessionManager.Role;
            View.NewName = SessionManager.Name;

            await CatchAndReportAsync(async () =>
            {
                var profile = await _apiService.GetProfileAsync();
                if (profile != null)
                {
                    View.Username = profile.Username;
                    View.DisplayName = profile.Name;
                    View.Role = profile.Role;
                    View.NewName = profile.Name;
                    View.PhotoUrl = profile.PhotoUrl;

                    SessionManager.Name = profile.Name;
                    SessionManager.Role = profile.Role;
                }

                await LoadSessionsAsync();
                await LoadActivitiesAsync();
            }, "Gagal memuat profil pengguna.");
        }

        // Memuat data Sessions dari backend API dan memperbarui tabel
        public async Task LoadSessionsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var sessions = await _apiService.GetSessionsAsync();
                View.SetSessionsDataSource(sessions);
            }, "Gagal memuat sesi aktif.");
        }

        // Memuat data Activities dari backend API dan memperbarui tabel
        public async Task LoadActivitiesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var activities = await _apiService.GetActivitiesAsync();
                View.SetActivitiesDataSource(activities);
            }, "Gagal memuat log aktivitas.");
        }

        // Memperbarui perubahan data Profile yang telah disunting pengguna
        public async Task UpdateProfileAsync()
        {
            string name = View.NewName?.Trim();
            string password = View.NewPassword;
            string photoPath = View.PhotoPath;

            if (string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Nama profil tidak boleh kosong.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var updated = await _apiService.UpdateProfileAsync(name, password, photoPath);
                if (updated != null)
                {
                    View.DisplayName = updated.Name;
                    View.NewName = updated.Name;
                    View.NewPassword = "";
                    View.PhotoPath = "";
                    View.PhotoUrl = updated.PhotoUrl;

                    SessionManager.Name = updated.Name;
                    View.ShowMessage("Profil dan Keamanan berhasil diperbarui.", "Sukses", false);
                }
            }, "Gagal menyimpan profil.");
        }

        // Fungsi pengendali logika RevokeSessionAsync
        public async Task RevokeSessionAsync(string sessionId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.RevokeSessionAsync(sessionId);
                if (success)
                {
                    View.ShowMessage("Sesi berhasil dihentikan.", "Sukses", false);
                    await LoadSessionsAsync();
                }
            }, "Gagal menghentikan sesi.");
        }
    }
}
