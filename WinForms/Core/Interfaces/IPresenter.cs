/* =========================================================================
 * MODULE   : IPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;

namespace TokoGrosirDesktop.Core.Interfaces
{
    public interface IPresenter
    {
        Task InitializeAsync();
    }
}
