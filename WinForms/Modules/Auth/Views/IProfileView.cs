/* =========================================================================
 * MODULE   : IProfileView
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using TokoGrosirDesktop.Core.Interfaces;
using TokoGrosirDesktop.Modules.Auth.Models;

namespace TokoGrosirDesktop.Modules.Auth.Views
{
    public interface IProfileView : IView
    {
        string DisplayName { get; set; }
        string Username { get; set; }
        string Role { get; set; }
        string NewName { get; set; }
        string NewPassword { get; set; }
        string PhotoPath { get; set; }
        string PhotoUrl { set; }

        void SetSessionsDataSource(List<UserSessionModel> sessions);
        void SetActivitiesDataSource(List<ActivityLogModel> activities);
    }
}
