/* =========================================================================
 * MODULE   : IPurchaseReturnInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Purchasing.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public interface IPurchaseReturnInputView : IView
    {
        int ExistingReturnId { get; }
        int SelectedPurchaseOrderId { get; set; }
        string RefundType { get; set; }
        string ReturnStatus { get; set; }
        string Notes { get; set; }
        List<PurchaseReturnItemRequest> ReturnItems { get; }

        void SetPurchaseOrdersDataSource(List<PurchaseOrderModel> orders);
        void SetItemsMaster(List<ItemModel> items);
        void SetUnitsMaster(List<UnitModel> units);
        void CloseView(bool isSuccess);
    }
}
