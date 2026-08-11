/* =========================================================================
 * MODULE   : UserInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.UserManagement.Models;
using TokoGrosirDesktop.Modules.UserManagement.Services;
using TokoGrosirDesktop.Modules.UserManagement.Views;

namespace TokoGrosirDesktop.Modules.UserManagement.Presenters
{
    public class UserInputPresenter : BasePresenter<IUserInputView>
    {
        private readonly UserApiService _apiService;

        public UserInputPresenter(IUserInputView view) : base(view)
        {
            _apiService = new UserApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.UserId.HasValue)
            {
                View.IsEditMode = true;
                await CatchAndReportAsync(async () =>
                {
                    var user = await _apiService.GetUserByIdAsync(View.UserId.Value);
                    if (user != null)
                    {
                        View.Username = user.Username;
                        View.DisplayName = user.Name;
                        View.SelectedRole = user.Role;
                        View.IsActive = user.IsActive;
                    }
                }, "Gagal memuat detail staff.");
            }
            else
            {
                View.IsEditMode = false;
                View.IsActive = true;
                View.SelectedRole = "KASIR";
            }
        }

        // Menyimpan data User baru ke database server backend
        public async Task SaveUserAsync()
        {
            string username = View.Username?.Trim();
            string name = View.DisplayName?.Trim();
            string password = View.Password;
            string role = View.SelectedRole;
            bool isActive = View.IsActive;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Username dan Nama wajib diisi.", "Peringatan", false);
                return;
            }

            if (!View.UserId.HasValue && string.IsNullOrEmpty(password))
            {
                View.ShowMessage("Password wajib diisi untuk pengguna baru.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new UserCrudRequest
                {
                    Username = username,
                    Name = name,
                    Password = string.IsNullOrEmpty(password) ? null : password,
                    Role = role,
                    IsActive = isActive
                };

                if (View.UserId.HasValue)
                {
                    var updated = await _apiService.UpdateUserAsync(View.UserId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Data staff berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateUserAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Pengguna baru berhasil dibuat.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan data staff.");
        }

        // Menghapus data User dari database server setelah konfirmasi pengguna
        public async Task DeleteUserAsync()
        {
            if (!View.UserId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteUserAsync(View.UserId.Value);
                View.ShowMessage("Data staff berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus staff.");
        }
    }
}
