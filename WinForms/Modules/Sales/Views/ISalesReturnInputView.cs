/* =========================================================================
 * MODULE   : ISalesReturnInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Sales.Models;

namespace TokoGrosirDesktop.Modules.Sales.Views
{
    public interface ISalesReturnInputView : IView
    {
        int ExistingReturnId { get; }
        int SelectedSaleId { get; set; }
        string RefundType { get; set; }
        string ReturnStatus { get; set; }
        string Notes { get; set; }
        List<SalesReturnItemRequest> ReturnItems { get; }

        void SetSalesDataSource(List<SaleSimpleModel> sales);
        void CloseView(bool isSuccess);
    }
}
