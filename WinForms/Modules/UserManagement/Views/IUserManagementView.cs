/* =========================================================================
 * MODULE   : IUserManagementView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.UserManagement.Models;

namespace TokoGrosirDesktop.Modules.UserManagement.Views
{
    public interface IUserManagementView : IView
    {
        string SearchKeyword { get; }
        string FilterRole { get; }
        string FilterStatus { get; }
        string SelectedPermissionRole { get; }

        void SetUsersDataSource(List<UserManagementModel> users);
        void SetPermissionsDataSource(List<PermissionRowModel> permissions);
    }
}
