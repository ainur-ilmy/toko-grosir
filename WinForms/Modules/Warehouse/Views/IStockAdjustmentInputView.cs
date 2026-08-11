/* =========================================================================
 * MODULE   : IStockAdjustmentInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public interface IStockAdjustmentInputView : IView
    {
        int SelectedWarehouseId { get; set; }
        int SelectedItemId { get; set; }
        decimal ActualQty { get; set; }
        string Reason { get; set; }
        string Notes { get; set; }

        void SetWarehousesDataSource(List<WarehouseModel> warehouses);
        void SetItemsDataSource(List<ItemModel> items);
        void CloseView(bool isSuccess);
    }
}
