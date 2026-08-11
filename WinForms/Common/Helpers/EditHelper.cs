/* =========================================================================
 * MODULE   : EditHelper
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Common.Helpers
{
    public static class EditHelper
    {
        public static async Task<bool> EditSelectedGridRowAsync<T>(
            IView view,
            DataGridView dgv,
            Func<T, Task> editActionAsync,
            string entityType = "data") where T : class
        {
            if (dgv == null || dgv.CurrentRow == null || !(dgv.CurrentRow.DataBoundItem is T item))
            {
                view?.ShowMessage($"Pilih {entityType} pada tabel yang ingin di-edit terlebih dahulu.", "Peringatan", false);
                return false;
            }

            try
            {
                await editActionAsync(item);
                return true;
            }
            catch (Exception ex)
            {
                view?.ShowMessage($"Gagal meng-edit {entityType}: {ex.Message}", "Error", true);
                return false;
            }
        }

        public static bool EditSelectedGridRow<T>(
            IView view,
            DataGridView dgv,
            Action<T> editAction,
            string entityType = "data") where T : class
        {
            if (dgv == null || dgv.CurrentRow == null || !(dgv.CurrentRow.DataBoundItem is T item))
            {
                view?.ShowMessage($"Pilih {entityType} pada tabel yang ingin di-edit terlebih dahulu.", "Peringatan", false);
                return false;
            }

            try
            {
                editAction(item);
                return true;
            }
            catch (Exception ex)
            {
                view?.ShowMessage($"Gagal meng-edit {entityType}: {ex.Message}", "Error", true);
                return false;
            }
        }
    }
}
