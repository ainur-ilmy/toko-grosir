/* =========================================================================
 * MODULE   : CustomerSupplierModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Models
{
    public class CustomerModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("price_level_id")]
        public int PriceLevelId { get; set; }

        [JsonPropertyName("price_level")]
        public PriceLevelModel PriceLevel { get; set; }

        public string PriceLevelName
        {
            get
            {
                if (PriceLevel != null)
                {
                    string code = !string.IsNullOrEmpty(PriceLevel.Code) ? PriceLevel.Code : "";
                    string name = !string.IsNullOrEmpty(PriceLevel.Name) ? PriceLevel.Name : "";
                    if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(name)) return $"{code} - {name}";
                    if (!string.IsNullOrEmpty(name)) return name;
                    if (!string.IsNullOrEmpty(code)) return code;
                }
                return "Eceran";
            }
        }

        [JsonPropertyName("credit_limit")]
        public decimal CreditLimit { get; set; }

        [JsonPropertyName("credit_term_days")]
        public int CreditTermDays { get; set; }
    }

    public class CustomerRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("price_level_id")]
        public int PriceLevelId { get; set; }

        [JsonPropertyName("credit_limit")]
        public decimal CreditLimit { get; set; }

        [JsonPropertyName("credit_term_days")]
        public int CreditTermDays { get; set; }
    }

    public class SupplierModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("contact_person")]
        public string ContactPerson { get; set; }
    }

    public class SupplierRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("contact_person")]
        public string ContactPerson { get; set; }
    }
}
