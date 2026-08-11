/* =========================================================================
 * MODULE   : ICategoryInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public interface ICategoryInputView : IView
    {
        int? CategoryId { get; }
        string CategoryCode { get; set; }
        string CategoryName { get; set; }
        int? SelectedParentId { get; set; }
        bool IsEditMode { set; }

        void SetParentCategoriesDataSource(List<CategoryModel> categories);
        void CloseView(bool isSuccess);
    }
}
