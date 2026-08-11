/* =========================================================================
 * MODULE   : IWarehouseInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public interface IWarehouseInputView : IView
    {
        int? WarehouseId { get; }
        string WarehouseCode { get; set; }
        string WarehouseName { get; set; }
        string Address { get; set; }
        WarehouseModel WarehouseToEdit { get; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
