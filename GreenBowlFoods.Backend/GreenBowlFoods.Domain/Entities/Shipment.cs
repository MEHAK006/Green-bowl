using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class Shipment
    {
        public int ShipmentID { get; set; }
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime ShipmentDate { get; set; }
        public string? Carrier { get; set; }
        public string? DriverName { get; set; }
        public string? TrailerNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? BOLNumber { get; set; }
        public int? PalletsLoaded { get; set; }
        public string? SealNumber { get; set; }
        public string ShipmentStatus { get; set; } = "Pending"; // Pending, In Transit, Delivered, Returned
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Order Order { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
        public virtual ICollection<OutboundInspection> OutboundInspections { get; set; } = new List<OutboundInspection>();
    }
}
