/* =========================================================================
 * MODULE   : ISalesReturnInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public interface ISalesReturnInputView : IView
    {
        int SelectedTransactionId { get; set; }
        string RefundType { get; set; }
        string Notes { get; set; }
        List<SalesReturnItemRequest> ReturnItems { get; }

        void SetTransactionsDataSource(List<PosTransactionModel> transactions);
        void SetItemsMaster(List<ItemModel> items);
        void SetUnitsMaster(List<UnitModel> units);
        void CloseView(bool isSuccess);
    }
}
