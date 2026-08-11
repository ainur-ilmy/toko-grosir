/* =========================================================================
 * MODULE   : IMasterBarangView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Views
{
    public interface IMasterBarangView : IView
    {
        string SearchKeyword { get; }
        int? SelectedCategoryId { get; }

        void SetCategoriesFilterDataSource(List<CategoryModel> categories);
        void SetItemsDataSource(List<ItemModel> items);
    }
}
