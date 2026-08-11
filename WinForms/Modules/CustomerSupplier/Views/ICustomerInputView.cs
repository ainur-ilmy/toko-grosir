/* =========================================================================
 * MODULE   : ICustomerInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public interface ICustomerInputView : IView
    {
        int? CustomerId { get; }
        string CustomerCode { get; set; }
        string CustomerName { get; set; }
        string Phone { get; set; }
        string Address { get; set; }
        int SelectedPriceLevelId { get; set; }
        decimal CreditLimit { get; set; }
        int CreditTermDays { get; set; }
        bool IsEditMode { set; }

        void SetPriceLevelsDataSource(List<PriceLevelModel> levels);
        void CloseView(bool isSuccess);
    }
}
