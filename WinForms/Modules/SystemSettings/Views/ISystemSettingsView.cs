/* =========================================================================
 * MODULE   : ISystemSettingsView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.SystemSettings.Views
{
    public interface ISystemSettingsView : IView
    {
        string StoreName { get; set; }
        string StoreAddress { get; set; }
        string StorePhone { get; set; }
        string ReceiptFooter { get; set; }

        void SetPaymentMethodsDataSource(List<PaymentMethodModel> list);
        void SetBackupsDataSource(List<BackupItemModel> list);
    }
}
