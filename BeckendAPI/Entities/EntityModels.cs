/* =========================================================================
 * MODULE   : EntityModels
 * DESKRIPSI: EF Core Entities Pelanggan (Customer) dan Pemasok (Supplier) (snake_case).
 * ========================================================================= */
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeckendAPI.Entities
{
    // Entity Master Pelanggan Toko
    [Table("customers")]
    public class Customer
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(100), Column("code")]
        public string Code { get; set; }

        [Required, MaxLength(255), Column("name")]
        public string Name { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("price_level_id")]
        public long? PriceLevelId { get; set; }

        [ForeignKey(nameof(PriceLevelId))]
        public virtual PriceLevel PriceLevel { get; set; }

        [Column("credit_limit", TypeName = "decimal(18,2)")]
        public decimal CreditLimit { get; set; } = 0m;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Entity Master Pemasok / Supplier
    [Table("suppliers")]
    public class Supplier
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(100), Column("code")]
        public string Code { get; set; }

        [Required, MaxLength(255), Column("name")]
        public string Name { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("contact_person")]
        public string ContactPerson { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
