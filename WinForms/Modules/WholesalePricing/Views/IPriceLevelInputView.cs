/* =========================================================================
 * MODULE   : IPriceLevelInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    public interface IPriceLevelInputView : IView
    {
        int? LevelId { get; }
        string LevelCode { get; set; }
        string LevelName { get; set; }
        string Description { get; set; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
