/* =========================================================================
 * MODULE   : ICustomerSupplierView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public interface ICustomerSupplierView : IView
    {
        string CustomerSearchKeyword { get; }
        string SupplierSearchKeyword { get; }

        void SetCustomersDataSource(List<CustomerModel> customers);
        void SetSuppliersDataSource(List<SupplierModel> suppliers);
    }
}
