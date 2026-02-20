using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBowlFoods.Domain.Entities
{
    [Table("ProductionLots")]
    public class ProductionLot
    {
        [Key]
        public int LotID { get; set; }

        [Required]
        [StringLength(20)]
        public string LotNumber { get; set; } = string.Empty;

        [Required]
        public int ProductID { get; set; }

        [Required]
        public DateTime ProductionDate { get; set; }

        public int? SupervisorID { get; set; }

        [Required]
        public int BaseLotNumber { get; set; }

        [StringLength(1)]
        public string? BatchSuffix { get; set; }

        [StringLength(20)]
        public string LotStatus { get; set; } = "In Progress";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool Status { get; set; } = true;

        // Navigation properties
        [ForeignKey("ProductID")]
        public virtual Product? Product { get; set; }

        [ForeignKey("SupervisorID")]
        public virtual User? Supervisor { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        [ForeignKey("UpdatedBy")]
        public virtual User? Updater { get; set; }

        // Computed property for backward compatibility
        [NotMapped]
        public int? LotId => LotID;
    }
}
