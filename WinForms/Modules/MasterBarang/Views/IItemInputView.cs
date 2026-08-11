/* =========================================================================
 * MODULE   : IItemInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Views
{
    public interface IItemInputView : IView
    {
        int? ItemId { get; }
        string ItemCode { get; set; }
        string ItemName { get; set; }
        int SelectedCategoryId { get; set; }
        int SelectedBaseUnitId { get; set; }
        decimal MinStock { get; set; }
        decimal MaxStock { get; set; }
        List<ItemUnitModel> Units { get; set; }
        bool IsEditMode { set; }

        void SetCategoriesDataSource(List<CategoryModel> categories);
        void SetBaseUnitsDataSource(List<UnitModel> units);
        void CloseView(bool isSuccess);
    }
}
