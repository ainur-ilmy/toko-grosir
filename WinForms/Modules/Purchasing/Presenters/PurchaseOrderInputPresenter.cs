/* =========================================================================
 * MODULE   : PurchaseOrderInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Services;
using TokoGrosirDesktop.Modules.Purchasing.Views;

namespace TokoGrosirDesktop.Modules.Purchasing.Presenters
{
    public class PurchaseOrderInputPresenter : BasePresenter<IPurchaseOrderInputView>
    {
        private readonly PurchasingApiService _apiService;

        public PurchaseOrderInputPresenter(IPurchaseOrderInputView view) : base(view)
        {
            _apiService = new PurchasingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var suppliers = await _apiService.GetSuppliersAsync();
                View.SetSuppliersDataSource(suppliers);

                var warehouses = await _apiService.GetWarehousesAsync();
                View.SetWarehousesDataSource(warehouses);

                var items = await _apiService.GetItemsAsync();
                View.SetItemsMaster(items);

                var units = await _apiService.GetUnitsAsync();
                View.SetUnitsMaster(units);

                PurchaseOrderModel po = View.PoToEdit;

                if (View.PurchaseOrderId.HasValue && View.PurchaseOrderId.Value > 0)
                {
                    var fetchedPo = await _apiService.GetPurchaseOrderByIdAsync(View.PurchaseOrderId.Value);
                    if (fetchedPo != null)
                    {
                        po = fetchedPo;
                    }
                }

                if (po != null)
                {
                    View.SelectedSupplierId = po.SupplierId;
                    View.SelectedWarehouseId = po.StockLocationId > 0 ? po.StockLocationId : po.WarehouseId;
                    View.Notes = po.Notes;

                    if (po.Details != null && po.Details.Count > 0)
                    {
                        var reqItems = new System.Collections.Generic.List<PurchaseOrderItemRequest>();
                        foreach (var d in po.Details)
                        {
                            reqItems.Add(new PurchaseOrderItemRequest
                            {
                                ItemUnitId = d.ItemUnitId,
                                ItemId = d.ItemId,
                                UnitId = d.UnitId,
                                Qty = d.Qty,
                                PriceSnapshot = d.PriceSnapshot,
                                CostPrice = d.PriceSnapshot
                            });
                        }
                        View.SetOrderItems(reqItems);
                    }
                }
            }, "Gagal inisialisasi form Purchase Order.");
        }

        // Menyimpan data PurchaseOrder baru ke database server backend
        public async Task SavePurchaseOrderAsync()
        {
            int supplierId = View.SelectedSupplierId;
            int warehouseId = View.SelectedWarehouseId;
            var items = View.Items;
            string notes = View.Notes?.Trim();

            if (supplierId <= 0 || warehouseId <= 0)
            {
                View.ShowMessage("Supplier dan Gudang wajib dipilih.", "Peringatan", false);
                return;
            }

            if (items == null || items.Count == 0)
            {
                View.ShowMessage("Item pembelian minimal harus berisi 1 produk.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new PurchaseOrderRequest
                {
                    PurchaseNumber = View.PoToEdit?.PurchaseNumber ?? $"PO-{System.DateTime.Now:yyyyMMddHHmmss}",
                    TransactionDate = View.PoToEdit?.TransactionDate ?? System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    SupplierId = supplierId,
                    StockLocationId = warehouseId,
                    WarehouseId = warehouseId,
                    Notes = notes,
                    Details = items,
                    Items = items
                };

                PurchaseOrderModel res = null;
                if (View.PurchaseOrderId.HasValue)
                {
                    res = await _apiService.UpdatePurchaseOrderAsync(View.PurchaseOrderId.Value, req);
                }
                else
                {
                    res = await _apiService.CreatePurchaseOrderAsync(req);
                }

                if (res != null)
                {
                    View.ShowMessage(View.PurchaseOrderId.HasValue ? "Purchase Order berhasil diperbarui." : "Purchase Order berhasil disimpan.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal menyimpan Purchase Order.");
        }
    }
}
