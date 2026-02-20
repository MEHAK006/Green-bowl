using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBowlFoods.Domain.Entities
{
    [Table("ProductionBatches")]
    public class ProductionBatch
    {
        [Key]
        public int BatchID { get; set; }

        [Required]
        public int LotID { get; set; }

        [Required]
        public int RecipeID { get; set; }

        public DateTime? StartTimeBatching { get; set; }

        public DateTime? EndTimeBatching { get; set; }

        public DateTime? StartTimeProcessing { get; set; }

        public DateTime? EndTimeProcessing { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? BatchWeight { get; set; }

        public int? PouchesProduced { get; set; }

        public int? CasesProduced { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool Status { get; set; } = true;

        // Navigation properties
        [ForeignKey("LotID")]
        public virtual ProductionLot? Lot { get; set; }

        [ForeignKey("RecipeID")]
        public virtual Recipe? Recipe { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        [ForeignKey("UpdatedBy")]
        public virtual User? Updater { get; set; }

        // Collection navigation properties
        public virtual ICollection<BatchIngredient>? BatchIngredients { get; set; }
        public virtual ICollection<EquipmentInspection>? EquipmentInspections { get; set; }
        public virtual ICollection<XRayCheck>? XRayChecks { get; set; }
        public virtual ICollection<ProcessingCCP>? ProcessingCCPs { get; set; }
        public virtual ICollection<QualityTest>? QualityTests { get; set; }

        // Computed property for backward compatibility
        [NotMapped]
        public string? BatchNumber => Lot?.LotNumber;

        [NotMapped]
        public int? BatchId => BatchID;
    }
}
