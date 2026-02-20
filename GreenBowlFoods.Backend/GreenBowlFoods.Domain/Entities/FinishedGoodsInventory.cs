using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBowlFoods.Domain.Entities
{
    // Note: DDL has typo "FinishedodsInventory" - update DDL or use this name
    [Table("FinishedodsInventory")]
    public class FinishedGoodsInventory
    {
        [Key]
        public int FGInventoryID { get; set; }

        [Required]
        public int LotID { get; set; }

        [Required]
        public int QuantityCases { get; set; }

        [Required]
        public int QuantityPouches { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        public DateTime? ProductionDate { get; set; }

        [StringLength(20)]
        public string InventoryStatus { get; set; } = "Available";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool Status { get; set; } = true;

        // Navigation properties
        [ForeignKey("LotID")]
        public virtual ProductionLot? Lot { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        [ForeignKey("UpdatedBy")]
        public virtual User? Updater { get; set; }

        // Computed properties for backward compatibility
        [NotMapped]
        public Product? Product => Lot?.Product;

        [NotMapped]
        public int? ProductId => Lot?.ProductID;

        [NotMapped]
        public string? QualityStatus => InventoryStatus;

        [NotMapped]
        public bool IsActive => Status;

        [NotMapped]
        public int QuantityAvailable => QuantityCases + QuantityPouches;

        [NotMapped]
        public DateTime? ModifiedDate => UpdatedAt;

        // This is the navigation property referenced in GreenBowlDbContext
        [NotMapped]
        public ProductionLot? ProductionLot => Lot;
    }
}
