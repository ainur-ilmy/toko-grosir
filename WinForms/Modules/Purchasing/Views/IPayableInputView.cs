/* =========================================================================
 * MODULE   : IPayableInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Purchasing.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public interface IPayableInputView : IView
    {
        int PayableId { get; }
        string InvoiceNo { set; }
        string SupplierName { set; }
        decimal RemainingAmount { set; }
        decimal PayAmount { get; set; }
        int SelectedPaymentMethodId { get; set; }
        string PaymentMethod { get; set; }
        string Notes { get; set; }

        void SetPaymentMethodsDataSource(List<PaymentMethodModel> methods);
        void CloseView(bool isSuccess);
    }
}
