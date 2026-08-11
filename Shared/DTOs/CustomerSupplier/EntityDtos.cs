/* =========================================================================
 * MODULE   : EntityDtos
 * DESKRIPSI: DTO Master Data Pelanggan (Customer) dan Pemasok (Supplier) (snake_case).
 * ========================================================================= */
using System;
using System.Text.Json.Serialization;

namespace Shared.DTOs.CustomerSupplier
{
    // DTO Master Data Pelanggan
    public class CustomerDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("price_level_id")]
        public long? PriceLevelId { get; set; }

        [JsonPropertyName("price_level_name")]
        public string PriceLevelName { get; set; }

        [JsonPropertyName("credit_limit")]
        public decimal CreditLimit { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }

    // DTO Master Data Pemasok / Supplier
    public class SupplierDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("contact_person")]
        public string ContactPerson { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
