/* =========================================================================
 * MODULE   : IView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
namespace TokoGrosirDesktop.Core.Interfaces
{
    public interface IView
    {
        bool IsLoading { get; set; }
        void ShowMessage(string message, string title, bool isError);
    }
}
