using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBowlFoods.Domain.Entities
{
    [Table("RawMaterialInventory")]
    public class RawMaterialInventory
    {
        [Key]
        public int InventoryID { get; set; }

        [Required]
        public int MaterialID { get; set; }

        [Required]
        public int SupplierID { get; set; }

        [Required]
        [StringLength(50)]
        public string LotNumber { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? WeightPerUnit { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalWeight { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        public DateTime? ProductionDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [Required]
        public DateTime ReceivingDate { get; set; }

        [StringLength(50)]
        public string? InvoiceNumber { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal QuantityUsed { get; set; } = 0;

        // Computed - SQLite doesn't support computed columns; calculated in getter
        [NotMapped]
        public decimal? QuantityRemaining => Quantity - QuantityUsed;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool Status { get; set; } = true;

        // Navigation properties
        [ForeignKey("MaterialID")]
        public virtual RawMaterial? Material { get; set; }

        [ForeignKey("SupplierID")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        [ForeignKey("UpdatedBy")]
        public virtual User? Updater { get; set; }

        // Collection navigation property
        public virtual ICollection<BatchIngredient>? BatchIngredients { get; set; }
    }
}
