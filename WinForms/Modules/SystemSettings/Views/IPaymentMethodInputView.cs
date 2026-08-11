/* =========================================================================
 * MODULE   : IPaymentMethodInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Modules.SystemSettings.Views
{
    public interface IPaymentMethodInputView : IView
    {
        int? PaymentMethodId { get; }
        string MethodCode { get; set; }
        string MethodName { get; set; }
        bool IsActive { get; set; }
        bool RequiresReference { get; set; }
        bool IsEditMode { set; }

        void CloseView(bool isSuccess);
    }
}
