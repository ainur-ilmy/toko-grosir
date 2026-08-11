/* =========================================================================
 * MODULE   : MasterBarangModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop (snake_case).
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Models
{
    public class ItemUnitBarcodeModel
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; }

        [JsonPropertyName("is_main")]
        public bool IsMain { get; set; } = true;
    }

    public class ItemUnitModel
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonIgnore]
        public ItemModel Item { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonIgnore]
        public UnitModel Unit { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; }

        [JsonIgnore]
        public string JsonUnitName { get => UnitName; set => UnitName = value; }

        [JsonIgnore]
        public string UnitNameDisplay => !string.IsNullOrEmpty(UnitName) ? UnitName : (Unit?.Name ?? "");

        [JsonPropertyName("unit_symbol")]
        public string UnitSymbol { get; set; }

        private string _barcode;

        [JsonPropertyName("barcode")]
        public string Barcode
        {
            get
            {
                if (!string.IsNullOrEmpty(_barcode)) return _barcode;
                if (Barcodes != null && Barcodes.Count > 0 && !string.IsNullOrEmpty(Barcodes[0].Barcode))
                {
                    return Barcodes[0].Barcode;
                }
                return "";
            }
            set
            {
                _barcode = value;
                if (Barcodes != null && Barcodes.Count > 0)
                {
                    Barcodes[0].Barcode = value;
                }
                else if (!string.IsNullOrEmpty(value))
                {
                    Barcodes = new List<ItemUnitBarcodeModel>
                    {
                        new ItemUnitBarcodeModel { Barcode = value, IsMain = true }
                    };
                }
            }
        }

        [JsonPropertyName("barcodes")]
        public List<ItemUnitBarcodeModel> Barcodes { get; set; } = new List<ItemUnitBarcodeModel>();

        [JsonPropertyName("prices")]
        public List<ItemPriceModel> Prices { get; set; } = new List<ItemPriceModel>();

        private decimal _conversionValue = 1.0m;
        [JsonPropertyName("conversion_value")]
        public decimal ConversionValue
        {
            get => _conversionValue;
            set
            {
                _conversionValue = value;
                _conversionFactor = value;
            }
        }

        private decimal _conversionFactor = 1.0m;
        [JsonPropertyName("conversion_factor")]
        public decimal ConversionFactor
        {
            get => _conversionFactor;
            set
            {
                _conversionFactor = value;
                _conversionValue = value;
            }
        }

        [JsonPropertyName("is_base_unit")]
        public bool IsBaseUnit { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal MaxStock { get; set; }
    }

    public class ItemModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("alias_name_1")]
        public string AliasName1 { get; set; }

        [JsonPropertyName("alias_name_2")]
        public string AliasName2 { get; set; }

        [JsonPropertyName("category_id")]
        public int? CategoryId { get; set; }

        [JsonPropertyName("sub_category_id")]
        public int? SubCategoryId { get; set; }

        [JsonIgnore]
        public CategoryModel Category { get; set; }

        [JsonPropertyName("category_name")]
        public string CategoryName { get; set; }

        [JsonIgnore]
        public string JsonCategoryName { get => CategoryName; set => CategoryName = value; }

        [JsonPropertyName("rack_location")]
        public string RackLocation { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "READY";

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        private decimal? _minStock;

        [JsonPropertyName("min_stock")]
        public decimal MinStock
        {
            get
            {
                if (_minStock.HasValue && _minStock.Value > 0) return _minStock.Value;
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list != null && list.Count > 0)
                {
                    var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                    if (baseUnit != null && baseUnit.MinStock > 0) return baseUnit.MinStock;
                }
                return _minStock ?? 0;
            }
            set => _minStock = value;
        }

        private decimal? _maxStock;

        [JsonPropertyName("max_stock")]
        public decimal MaxStock
        {
            get
            {
                if (_maxStock.HasValue && _maxStock.Value > 0) return _maxStock.Value;
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list != null && list.Count > 0)
                {
                    var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                    if (baseUnit != null && baseUnit.MaxStock > 0) return baseUnit.MaxStock;
                }
                return _maxStock ?? 0;
            }
            set => _maxStock = value;
        }

        private int? _baseUnitId;

        [JsonPropertyName("base_unit_id")]
        public int? BaseUnitId
        {
            get
            {
                if (_baseUnitId.HasValue && _baseUnitId.Value > 0) return _baseUnitId.Value;
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list != null && list.Count > 0)
                {
                    var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                    if (baseUnit != null && baseUnit.UnitId > 0) return baseUnit.UnitId;
                }
                return _baseUnitId;
            }
            set => _baseUnitId = value;
        }

        private string _baseUnitName;

        [JsonPropertyName("base_unit_name")]
        public string BaseUnitName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_baseUnitName)) return _baseUnitName;
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list != null && list.Count > 0)
                {
                    var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                    if (baseUnit != null && !string.IsNullOrWhiteSpace(baseUnit.UnitNameDisplay))
                    {
                        return baseUnit.UnitNameDisplay;
                    }
                }
                return "";
            }
            set => _baseUnitName = value;
        }

        private List<ItemUnitModel> _units = new List<ItemUnitModel>();

        [JsonPropertyName("units")]
        public List<ItemUnitModel> Units
        {
            get => _units;
            set => _units = value ?? new List<ItemUnitModel>();
        }

        [JsonIgnore]
        public List<ItemUnitModel> ItemUnits
        {
            get => _units;
            set => _units = value ?? new List<ItemUnitModel>();
        }

        [JsonIgnore]
        public string Barcode
        {
            get
            {
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list != null && list.Count > 0)
                {
                    var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                    if (baseUnit != null && !string.IsNullOrEmpty(baseUnit.Barcode))
                    {
                        return baseUnit.Barcode;
                    }
                }
                return "";
            }
        }

        [JsonIgnore]
        public string UnitsSummary
        {
            get
            {
                var list = Units != null && Units.Count > 0 ? Units : ItemUnits;
                if (list == null || list.Count == 0) return !string.IsNullOrEmpty(BaseUnitName) ? $"{BaseUnitName} (Utama)" : "";

                var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit) ?? list.FirstOrDefault();
                var otherUnits = list.Where(u => u != baseUnit).ToList();

                string baseStr = baseUnit != null ? $"{baseUnit.UnitNameDisplay} (Utama)" : BaseUnitName;
                if (otherUnits.Count == 0) return baseStr;

                var othersStr = string.Join(", ", otherUnits.Select(u => $"{u.UnitNameDisplay} ({u.ConversionValue:G29} {baseUnit?.UnitNameDisplay ?? ""})"));
                return $"{baseStr} | Turunan: {othersStr}";
            }
        }
    }

    public class ItemCrudRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("alias_name_1")]
        public string AliasName1 { get; set; }

        [JsonPropertyName("alias_name_2")]
        public string AliasName2 { get; set; }

        [JsonPropertyName("category_id")]
        public int CategoryId { get; set; }

        [JsonPropertyName("sub_category_id")]
        public int? SubCategoryId { get; set; }

        [JsonPropertyName("rack_location")]
        public string RackLocation { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "READY";

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("base_unit_id")]
        public int BaseUnitId { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal MaxStock { get; set; }

        [JsonPropertyName("units")]
        public List<ItemUnitModel> Units { get; set; } = new List<ItemUnitModel>();
    }
}
