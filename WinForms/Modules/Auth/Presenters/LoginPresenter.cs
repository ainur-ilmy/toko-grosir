/* =========================================================================
 * MODULE   : LoginPresenter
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
    public class LoginPresenter : BasePresenter<ILoginView>
    {
        private readonly AuthApiService _apiService;

        public LoginPresenter(ILoginView view) : base(view)
        {
            _apiService = new AuthApiService();
        }

        // Fungsi pengendali logika LoginAsync
        public async Task LoginAsync()
        {
            string username = View.Username?.Trim();
            string password = View.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                View.ShowMessage("Username dan Password wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var loginData = await _apiService.LoginAsync(username, password);
                if (loginData != null && loginData.User != null)
                {
                    SessionManager.UserId = loginData.User.Id;
                    SessionManager.Username = loginData.User.Username;
                    SessionManager.Name = loginData.User.Name;
                    SessionManager.Role = loginData.User.Role;
                    SessionManager.Token = loginData.Token;

                    View.HideView();
                    View.CloseView();
                }
            }, "Username atau Password salah.");
        }
    }
}
