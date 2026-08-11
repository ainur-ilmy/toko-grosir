/* =========================================================================
 * MODULE   : IMasterKategoriSatuanView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public interface IMasterKategoriSatuanView : IView
    {
        void SetCategoriesDataSource(List<CategoryModel> categories);
        void SetUnitsDataSource(List<UnitModel> units);
    }
}
