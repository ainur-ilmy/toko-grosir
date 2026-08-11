/* =========================================================================
 * MODULE   : RolePermission
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
namespace TokoGrosirDesktop.Common.Constants
{
    public static class RolePermission
    {
        public const string SuperAdmin = "SUPERADMIN";
        public const string Admin = "ADMIN";
        public const string Gudang = "GUDANG";
        public const string Kasir = "KASIR";

        public static class Keys
        {
            public const string PosCheckout = "pos_checkout";
            public const string PosReturn = "pos_return";
            public const string ManageItems = "manage_items";
            public const string ManageSuppliers = "manage_suppliers";
            public const string ManageCustomers = "manage_customers";
            public const string ManagePurchases = "manage_purchases";
            public const string ManageInventory = "manage_inventory";
            public const string ViewReports = "view_reports";
        }
    }
}
