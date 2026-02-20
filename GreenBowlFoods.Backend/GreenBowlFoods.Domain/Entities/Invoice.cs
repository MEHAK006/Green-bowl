using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal ShippingCost { get; set; } = 0;
        // TotalAmount is computed in database as (Subtotal + TaxAmount - DiscountAmount + ShippingCost)
        public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Partial, Paid, Overdue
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
    }
}
