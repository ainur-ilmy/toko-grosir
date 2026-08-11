/* =========================================================================
 * MODULE   : ApiClientFactory
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using TokoGrosirDesktop.Core.Session;

namespace TokoGrosirDesktop.Core.Http
{
    public static class ApiClientFactory
    {
        private static readonly HttpClient _sharedClient = new HttpClient();

        static ApiClientFactory()
        {
            _sharedClient.DefaultRequestHeaders.Accept.Clear();
            _sharedClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Fungsi pengendali logika GetClient
        public static HttpClient GetClient()
        {
            if (SessionManager.IsLoggedIn)
            {
                _sharedClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.Token);
            }
            else
            {
                _sharedClient.DefaultRequestHeaders.Authorization = null;
            }
            return _sharedClient;
        }
    }
}
