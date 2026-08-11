/* =========================================================================
 * MODULE   : ISalesCreditView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.SalesCredit.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public interface ISalesCreditView : IView
    {
        string ReceivableSearchKeyword { get; }
        string ReturnSearchKeyword { get; }

        void SetReceivablesDataSource(List<CustomerReceivableModel> list);
        void SetSalesReturnsDataSource(List<SalesReturnModel> list);
    }
}
