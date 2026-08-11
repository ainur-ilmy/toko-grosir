/* =========================================================================
 * MODULE   : IUnitInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public interface IUnitInputView : IView
    {
        int? UnitId { get; }
        string UnitName { get; set; }
        string UnitDescription { get; set; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
