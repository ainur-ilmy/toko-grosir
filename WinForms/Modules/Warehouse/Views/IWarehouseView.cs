/* =========================================================================
 * MODULE   : IWarehouseView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public interface IWarehouseView : IView
    {
        string StockSearchKeyword { get; }
        int? SelectedWarehouseFilterId { get; }
        int? SelectedCardItemId { get; }

        WarehouseModel GetSelectedWarehouse();
        void SetWarehousesDataSource(List<WarehouseModel> warehouses);
        void SetWarehousesFilterDataSource(List<WarehouseModel> warehouses);
        void SetInventoryStocksDataSource(List<InventoryStockModel> stocks);
        void SetCriticalStocksDataSource(List<InventoryStockModel> stocks);
        void SetItemsComboDataSource(List<ItemModel> items);
        void SetStockCardsDataSource(List<StockCardModel> cards);
        void SetStockAdjustmentsDataSource(List<StockAdjustmentModel> adjustments);
    }
}
