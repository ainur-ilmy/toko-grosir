/* =========================================================================
 * MODULE   : CurrencyFormatter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Globalization;

namespace TokoGrosirDesktop.Common.Helpers
{
    public static class CurrencyFormatter
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");

        // Fungsi pengendali logika ToRupiah
        public static string ToRupiah(decimal amount)
        {
            return string.Format(IdCulture, "Rp {0:N0}", amount);
        }

        // Fungsi pengendali logika ToRupiah
        public static string ToRupiah(double amount)
        {
            return ToRupiah((decimal)amount);
        }
    }
}
