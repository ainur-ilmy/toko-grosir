/* =========================================================================
 * MODULE   : IPurchaseOrderInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public interface IPurchaseOrderInputView : IView
    {
        int? PurchaseOrderId { get; }
        PurchaseOrderModel PoToEdit { get; }
        bool IsReadOnly { get; }

        int SelectedSupplierId { get; set; }
        int SelectedWarehouseId { get; set; }
        string Notes { get; set; }
        List<PurchaseOrderItemRequest> Items { get; }

        void SetSuppliersDataSource(List<SupplierModel> suppliers);
        void SetWarehousesDataSource(List<WarehouseModel> warehouses);
        void SetItemsMaster(List<ItemModel> items);
        void SetUnitsMaster(List<UnitModel> units);
        void SetOrderItems(List<PurchaseOrderItemRequest> items);
        void CloseView(bool isSuccess);
    }
}
