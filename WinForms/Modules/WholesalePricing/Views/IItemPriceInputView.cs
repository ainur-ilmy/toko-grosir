/* =========================================================================
 * MODULE   : IItemPriceInputView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    public interface IItemPriceInputView : IView
    {
        int SelectedItemId { get; }
        int SelectedItemUnitId { get; set; }
        int SelectedPriceLevelId { get; set; }
        decimal MinQty { get; set; }
        decimal UnitPrice { get; set; }

        void SetItemUnitsDataSource(List<ItemUnitModel> units);
        void SetPriceLevelsDataSource(List<PriceLevelModel> levels);
        void CloseView(bool isSuccess);
    }
}
