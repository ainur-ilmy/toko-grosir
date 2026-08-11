/* =========================================================================
 * MODULE   : IPosView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Pos.Views
{
    public interface IPosView : IView
    {
        string BarcodeScanInput { get; set; }
        int SelectedCustomerId { get; set; }
        int SelectedWarehouseId { get; set; }
        List<PosCartItemModel> CartItems { get; }
        decimal GrandTotal { get; }

        void AddOrUpdateCartItem(PosCartItemModel newItem);
        void SetCustomersDataSource(List<CustomerModel> customers);
        void SetWarehousesDataSource(List<WarehouseModel> warehouses);
        void UpdateCartGrid();
        void ClearCart();
    }
}
