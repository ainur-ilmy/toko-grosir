/* =========================================================================
 * MODULE   : IPurchasingView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Purchasing.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public interface IPurchasingView : IView
    {
        string PoSearchKeyword { get; }
        string PayableSearchKeyword { get; }
        string ReturnSearchKeyword { get; }

        void SetPurchaseOrdersDataSource(List<PurchaseOrderModel> list);
        void SetPayablesDataSource(List<SupplierPayableModel> list);
        void SetPurchaseReturnsDataSource(List<PurchaseReturnModel> list);
        PurchaseOrderModel GetSelectedPurchaseOrder();
    }
}
