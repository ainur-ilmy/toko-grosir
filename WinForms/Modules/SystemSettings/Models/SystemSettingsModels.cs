/* =========================================================================
 * MODULE   : SystemSettingsModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.SystemSettings.Models
{
    public class StoreProfileModel
    {
        [JsonPropertyName("store_name")]
        public string StoreName { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("receipt_footer")]
        public string ReceiptFooter { get; set; }
    }

    public class PaymentMethodModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }

        [JsonPropertyName("requires_reference")]
        public bool RequiresReference { get; set; }
    }

    public class PaymentMethodRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }

        [JsonPropertyName("requires_reference")]
        public bool RequiresReference { get; set; }
    }

    public class BackupItemModel
    {
        [JsonPropertyName("file_name")]
        public string FileName { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("size_bytes")]
        public long SizeBytes { get; set; }

        [JsonPropertyName("download_url")]
        public string DownloadUrl { get; set; }
    }
}
