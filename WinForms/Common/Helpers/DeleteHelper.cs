/* =========================================================================
 * MODULE   : DeleteHelper
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Common.Helpers
{
    public static class DeleteHelper
    {
        // Fungsi pengendali logika ConfirmAndDeleteAsync
        public static async Task<bool> ConfirmAndDeleteAsync(
            IView view,
            string itemName,
            Func<Task<bool>> deleteActionAsync,
            string entityType = "data")
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                view?.ShowMessage($"Pilih {entityType} yang ingin dihapus terlebih dahulu.", "Peringatan", false);
                return false;
            }

            var confirm = MessageBox.Show(
                $"Apakah Anda yakin ingin menghapus {entityType} '{itemName}'?",
                "Konfirmasi Hapus Data",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return false;

            try
            {
                if (view != null) view.IsLoading = true;
                bool success = await deleteActionAsync();
                if (success)
                {
                    view?.ShowMessage($"{entityType} '{itemName}' berhasil dihapus.", "Sukses", false);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (!msg.StartsWith("Gagal", StringComparison.OrdinalIgnoreCase) && 
                    !msg.StartsWith("Barang", StringComparison.OrdinalIgnoreCase) && 
                    !msg.StartsWith("Satuan", StringComparison.OrdinalIgnoreCase) && 
                    !msg.StartsWith("Kategori", StringComparison.OrdinalIgnoreCase))
                {
                    msg = $"Gagal menghapus {entityType}: {msg}";
                }
                view?.ShowMessage(msg, "Peringatan Hapus Data", true);
                return false;
            }
            finally
            {
                if (view != null) view.IsLoading = false;
            }
        }

        // Fungsi pengendali logika ConfirmAndDeleteAsync
        public static async Task<bool> ConfirmAndDeleteAsync(
            IView view,
            string itemName,
            Func<Task> deleteActionAsync,
            string entityType = "data")
        {
            return await ConfirmAndDeleteAsync(view, itemName, async () => { await deleteActionAsync(); return true; }, entityType);
        }

        public static async Task<bool> ConfirmAndDeleteSelectedGridRowAsync<T>(
            IView view,
            DataGridView dgv,
            Func<T, string> getItemNameFunc,
            Func<T, Task<bool>> deleteActionAsync,
            string entityType = "data") where T : class
        {
            if (dgv == null || dgv.CurrentRow == null || dgv.CurrentRow.DataBoundItem == null)
            {
                view?.ShowMessage($"Silakan pilih baris {entityType} yang ingin dihapus dari tabel terlebih dahulu.", "Peringatan", false);
                return false;
            }

            var selectedItem = dgv.CurrentRow.DataBoundItem as T;
            if (selectedItem == null)
            {
                view?.ShowMessage($"Data {entityType} tidak valid.", "Peringatan", false);
                return false;
            }

            string itemName = getItemNameFunc != null ? getItemNameFunc(selectedItem) : selectedItem.ToString();
            return await ConfirmAndDeleteAsync(view, itemName, () => deleteActionAsync(selectedItem), entityType);
        }

        public static async Task<bool> ConfirmAndDeleteSelectedGridRowAsync<T>(
            IView view,
            DataGridView dgv,
            Func<T, string> getItemNameFunc,
            Func<T, Task> deleteActionAsync,
            string entityType = "data") where T : class
        {
            return await ConfirmAndDeleteSelectedGridRowAsync<T>(view, dgv, getItemNameFunc, async item => { await deleteActionAsync(item); return true; }, entityType);
        }
    }
}
