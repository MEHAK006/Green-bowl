using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class Equipment
    {
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string? EquipmentType { get; set; } // Scale, Tray, Conveyer, Container, Kettle, Helix, Funnel, Hopper, Filler, Autoclave, X-Ray Machine
        public string EquipmentStatus { get; set; } = "Operational"; // Operational, Maintenance, Out of Service
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<EquipmentInspection> EquipmentInspections { get; set; } = new List<EquipmentInspection>();
    }
}
