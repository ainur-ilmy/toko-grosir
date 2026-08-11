/* =========================================================================
 * MODULE   : ISupplierInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public interface ISupplierInputView : IView
    {
        int? SupplierId { get; }
        string SupplierCode { get; set; }
        string SupplierName { get; set; }
        string Phone { get; set; }
        string Address { get; set; }
        string ContactPerson { get; set; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
