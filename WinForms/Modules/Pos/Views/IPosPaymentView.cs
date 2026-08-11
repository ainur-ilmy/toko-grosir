/* =========================================================================
 * MODULE   : IPosPaymentView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.Pos.Views
{
    public interface IPosPaymentView : IView
    {
        decimal GrandTotal { get; }
        decimal TotalPaid { get; }
        decimal ChangeAmount { get; }
        bool IsCredit { get; set; }
        string DueDate { get; }
        string Notes { get; set; }
        List<PosPaymentDetailRequest> Payments { get; }

        void SetPaymentMethodsMaster(List<PaymentMethodModel> methods);
        void UpdatePaymentSummary();
        void CloseView(bool isSuccess);
    }
}
