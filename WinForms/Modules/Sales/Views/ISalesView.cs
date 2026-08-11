/* =========================================================================
 * MODULE   : ISalesView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Sales.Models;

namespace TokoGrosirDesktop.Modules.Sales.Views
{
    public interface ISalesView : IView
    {
        void BindReceivables(List<CustomerReceivableModel> receivables);
        void BindSalesReturns(List<SalesReturnModel> returns);
    }
}
