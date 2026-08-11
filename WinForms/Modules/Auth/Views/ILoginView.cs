/* =========================================================================
 * MODULE   : ILoginView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.Auth.Views
{
    public interface ILoginView : IView
    {
        string Username { get; }
        string Password { get; }
        void HideView();
        void CloseView();
    }
}
