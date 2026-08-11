/* =========================================================================
 * MODULE   : UserManagementPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.UserManagement.Models;
using TokoGrosirDesktop.Modules.UserManagement.Services;
using TokoGrosirDesktop.Modules.UserManagement.Views;

namespace TokoGrosirDesktop.Modules.UserManagement.Presenters
{
    public class UserManagementPresenter : BasePresenter<IUserManagementView>
    {
        private readonly UserApiService _apiService;
        private Dictionary<string, Dictionary<string, bool>> _permissionsMatrix;

        public UserManagementPresenter(IUserManagementView view) : base(view)
        {
            _apiService = new UserApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadUsersAsync();
            await LoadPermissionsAsync();
        }

        // Memuat data Users dari backend API dan memperbarui tabel
        public async Task LoadUsersAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                string search = View.SearchKeyword;
                string role = View.FilterRole;
                if (role == "SEMUA") role = null;

                string isActive = View.FilterStatus;
                if (isActive == "SEMUA") isActive = null;
                else if (isActive == "AKTIF") isActive = "true";
                else if (isActive == "NONAKTIF") isActive = "false";

                var list = await _apiService.GetUsersAsync(search, role, isActive);
                if (list != null)
                {
                    View.SetUsersDataSource(list);
                }
            }, "Gagal memuat daftar staff.");
        }

        // Menghapus data User dari database server setelah konfirmasi pengguna
        public async Task DeleteUserAsync(int userId)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeleteUserAsync(userId);
                if (success)
                {
                    View.ShowMessage("Staff berhasil dihapus atau dinonaktifkan secara aman.", "Sukses", false);
                    await LoadUsersAsync();
                }
            }, "Gagal menghapus staff.");
        }

        // Memuat data Permissions dari backend API dan memperbarui tabel
        public async Task LoadPermissionsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                _permissionsMatrix = await _apiService.GetPermissionsAsync();
                DisplaySelectedRolePermissions();
            }, "Gagal memuat matriks hak akses.");
        }

        // Fungsi pengendali logika DisplaySelectedRolePermissions
        public void DisplaySelectedRolePermissions()
        {
            if (_permissionsMatrix == null) return;

            string role = View.SelectedPermissionRole;
            if (string.IsNullOrEmpty(role) || role == "SUPERADMIN")
            {
                View.SetPermissionsDataSource(new List<PermissionRowModel>());
                return;
            }

            if (_permissionsMatrix.TryGetValue(role, out var perms))
            {
                var list = new List<PermissionRowModel>();
                foreach (var kvp in perms)
                {
                    string module = "Lainnya";
                    string featureName = kvp.Key;

                    switch (kvp.Key)
                    {
                        case "pos_checkout":
                            module = "Kasir POS";
                            featureName = "Proses Transaksi Kasir POS (Checkout)";
                            break;
                        case "pos_return":
                            module = "Kasir POS";
                            featureName = "Retur Penjualan Kasir POS";
                            break;
                        case "manage_items":
                            module = "Katalog & Harga";
                            featureName = "Kelola Master Barang & Tier Harga Grosir";
                            break;
                        case "manage_suppliers":
                            module = "Purchasing PO";
                            featureName = "Kelola Master Supplier";
                            break;
                        case "manage_customers":
                            module = "Penjualan & Piutang";
                            featureName = "Kelola Pelanggan & Tagihan Piutang";
                            break;
                        case "manage_purchases":
                            module = "Purchasing PO";
                            featureName = "Kelola Nota PO, Pembayaran & Retur Pembelian";
                            break;
                        case "manage_inventory":
                            module = "Stok Warehouse";
                            featureName = "Kelola Stok Warehouse & Adjustment";
                            break;
                        case "view_reports":
                            module = "Laporan Analitik";
                            featureName = "Lihat Laporan Laba Rugi & Analitik Toko";
                            break;
                    }

                    list.Add(new PermissionRowModel
                    {
                        Module = module,
                        FeatureName = featureName,
                        Key = kvp.Key,
                        IsAllowed = kvp.Value
                    });
                }
                View.SetPermissionsDataSource(list);
            }
            else
            {
                View.SetPermissionsDataSource(new List<PermissionRowModel>());
            }
        }

        // Menyimpan data Permissions baru ke database server backend
        public async Task SavePermissionsAsync(List<PermissionRowModel> permissionRows)
        {
            string role = View.SelectedPermissionRole;
            if (string.IsNullOrEmpty(role) || role == "SUPERADMIN")
            {
                View.ShowMessage("Hak akses SUPERADMIN memiliki akses penuh dan tidak dapat diubah.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var dict = new Dictionary<string, bool>();
                foreach (var row in permissionRows)
                {
                    dict[row.Key] = row.IsAllowed;
                }

                bool success = await _apiService.UpdatePermissionsAsync(role, dict);
                if (success)
                {
                    View.ShowMessage($"Hak akses granular untuk role '{role}' berhasil diperbarui.", "Sukses", false);
                    await LoadPermissionsAsync();
                }
            }, "Gagal menyimpan hak akses.");
        }
    }
}
