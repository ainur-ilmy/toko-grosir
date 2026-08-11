/* =========================================================================
 * MODULE   : IWholesalePricingView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    public interface IWholesalePricingView : IView
    {
        int? SelectedItemId { get; }

        void SetPriceLevelsDataSource(List<PriceLevelModel> levels);
        void SetItemsComboDataSource(List<ItemModel> items);
        void SetItemPricesDataSource(List<ItemPriceModel> itemPrices);
        void SetPriceHistoriesDataSource(List<PriceHistoryModel> histories);
    }
}
