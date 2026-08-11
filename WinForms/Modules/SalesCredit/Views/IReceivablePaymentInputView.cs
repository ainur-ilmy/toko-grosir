/* =========================================================================
 * MODULE   : IReceivablePaymentInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public interface IReceivablePaymentInputView : IView
    {
        int ReceivableId { get; }
        string InvoiceNo { set; }
        string CustomerName { set; }
        decimal RemainingAmount { set; }
        decimal PayAmount { get; set; }
        int SelectedPaymentMethodId { get; set; }
        string Notes { get; set; }

        void SetPaymentMethodsDataSource(List<PaymentMethodModel> methods);
        void CloseView(bool isSuccess);
    }
}
