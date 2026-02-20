using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? PaymentTerms { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
