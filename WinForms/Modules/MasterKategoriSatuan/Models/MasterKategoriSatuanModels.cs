/* =========================================================================
 * MODULE   : MasterKategoriSatuanModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models
{
    public class CategoryModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("parent_id")]
        public int? ParentId { get; set; }

        [JsonPropertyName("parent")]
        public CategoryModel Parent { get; set; }

        [JsonPropertyName("parent_name")]
        public string JsonParentName { get; set; }

        public string ParentName => Parent != null ? Parent.Name : (!string.IsNullOrEmpty(JsonParentName) ? JsonParentName : "-");

        [JsonPropertyName("sub_categories")]
        public List<CategoryModel> SubCategories { get; set; }
    }

    public class CategoryRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("parent_id")]
        public int? ParentId { get; set; }
    }

    public class UnitModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }
    }

    public class UnitRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }
    }
}
