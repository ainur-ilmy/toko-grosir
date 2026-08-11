/* =========================================================================
 * MODULE   : IUserInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.UserManagement.Views
{
    public interface IUserInputView : IView
    {
        int? UserId { get; }
        string Username { get; set; }
        string DisplayName { get; set; }
        string Password { get; set; }
        string SelectedRole { get; set; }
        bool IsActive { get; set; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
