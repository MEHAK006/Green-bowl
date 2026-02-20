using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GreenBowlFoods.Web.Models
{
    public class ProductionViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Batch Number")]
        public string BatchNumber { get; set; }

        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Display(Name = "Product Code")]
        public string ProductCode { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Planned Quantity")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal PlannedQuantity { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Produced Quantity")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal ProducedQuantity { get; set; }

        [Display(Name = "Scheduled Start")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime ScheduledStart { get; set; }

        [Display(Name = "Scheduled End")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime ScheduledEnd { get; set; }

        [Display(Name = "Actual Start")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? ActualStart { get; set; }

        [Display(Name = "Actual End")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? ActualEnd { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNumber { get; set; }

        [Display(Name = "Equipment Assigned")]
        public string EquipmentName { get; set; }

        [Display(Name = "Equipment ID")]
        public string EquipmentId { get; set; }

        [Display(Name = "Production Line")]
        public string ProductionLine { get; set; }

        [Display(Name = "Shift")]
        public string Shift { get; set; }

        [Display(Name = "Operator")]
        public string OperatorName { get; set; }

        [Display(Name = "Supervisor")]
        public string SupervisorName { get; set; }

        [Display(Name = "Raw Materials Used")]
        public List<BatchIngredientViewModel> Ingredients { get; set; } = new List<BatchIngredientViewModel>();

        [Display(Name = "Temperature Monitoring")]
        public List<TemperatureLogViewModel> TemperatureLogs { get; set; } = new List<TemperatureLogViewModel>();

        [Display(Name = "Equipment Inspections")]
        public bool EquipmentInspectionPassed { get; set; }

        [Display(Name = "Last Equipment Inspection")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? LastEquipmentInspection { get; set; }

        [Display(Name = "Allergen Warnings")]
        public List<string> AllergenWarnings { get; set; } = new List<string>();

        [Display(Name = "Quality Hold")]
        public bool IsOnQualityHold { get; set; }

        [Display(Name = "Hold Reason")]
        public string QualityHoldReason { get; set; }

        [Display(Name = "Hold Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? QualityHoldDate { get; set; }

        [Display(Name = "Production Notes")]
        public string Notes { get; set; }

        [Display(Name = "Waste/Loss")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal WasteQuantity { get; set; }

        [Display(Name = "Yield %")]
        [DisplayFormat(DataFormatString = "{0:P1}")]
        public decimal YieldPercentage { get; set; }

        [Display(Name = "Created Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Created By")]
        public string CreatedBy { get; set; }

        [Display(Name = "Last Modified Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? LastModifiedDate { get; set; }

        [Display(Name = "Last Modified By")]
        public string LastModifiedBy { get; set; }
    }

    public class CreateBatchViewModel
    {
        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required]
        [Display(Name = "Planned Quantity")]
        [Range(0.01, double.MaxValue)]
        public decimal PlannedQuantity { get; set; }

        [Required]
        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Required]
        [Display(Name = "Scheduled Start")]
        public DateTime ScheduledStart { get; set; }

        [Required]
        [Display(Name = "Scheduled End")]
        public DateTime ScheduledEnd { get; set; }

        [Required]
        [Display(Name = "Equipment")]
        public int EquipmentId { get; set; }

        [Display(Name = "Equipment Name")]
        public string EquipmentName { get; set; }

        [Required]
        [Display(Name = "Production Line")]
        public string ProductionLine { get; set; }

        [Required]
        [Display(Name = "Shift")]
        public string Shift { get; set; }

        [Required]
        [Display(Name = "Operator")]
        public int OperatorId { get; set; }

        [Display(Name = "Operator Name")]
        public string OperatorName { get; set; }

        [Display(Name = "Supervisor")]
        public int? SupervisorId { get; set; }

        [Display(Name = "Supervisor Name")]
        public string SupervisorName { get; set; }

        [Display(Name = "Raw Materials")]
        public List<BatchIngredientViewModel> Ingredients { get; set; } = new List<BatchIngredientViewModel>();

        [Display(Name = "Production Notes")]
        public string Notes { get; set; }

        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Normal";
    }

    public class EditBatchViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Batch Number")]
        public string BatchNumber { get; set; }

        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Planned Quantity")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal PlannedQuantity { get; set; }

        [Required]
        [Display(Name = "Produced Quantity")]
        [Range(0, double.MaxValue)]
        public decimal ProducedQuantity { get; set; }

        [Display(Name = "Actual Start")]
        public DateTime? ActualStart { get; set; }

        [Display(Name = "Actual End")]
        public DateTime? ActualEnd { get; set; }

        [Required]
        [Display(Name = "Waste/Loss")]
        [Range(0, double.MaxValue)]
        public decimal WasteQuantity { get; set; }

        [Display(Name = "Equipment Inspection Passed")]
        public bool EquipmentInspectionPassed { get; set; }

        [Display(Name = "Quality Hold")]
        public bool IsOnQualityHold { get; set; }

        [Display(Name = "Hold Reason")]
        public string QualityHoldReason { get; set; }

        [Display(Name = "Production Notes")]
        public string Notes { get; set; }
    }

    public class ProductionListViewModel
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TodayCount { get; set; }
        public int InProgressCount { get; set; }
        public int PendingQualityCount { get; set; }
        public decimal TotalPlannedQuantity { get; set; }
        public decimal TotalProducedQuantity { get; set; }
        public decimal AverageYield { get; set; }
        public List<ProductionViewModel> Batches { get; set; } = new List<ProductionViewModel>();
        public string SearchTerm { get; set; } = string.Empty;
        public string SelectedStatus { get; set; } = string.Empty;
        public string SelectedShift { get; set; } = string.Empty;
    }

    public class ProductionHistoryViewModel
    {
        public int BatchId { get; set; }
        public string BatchNumber { get; set; }
        public string ProductName { get; set; }
        public DateTime TimestampStart { get; set; }
        public DateTime TimestampEnd { get; set; }
        public string EventType { get; set; }
        public string EventDetails { get; set; }
        public string RecordedBy { get; set; }
        public decimal? TemperatureReading { get; set; }
        public string EquipmentId { get; set; }
        public string Notes { get; set; }
    }

    public class BatchIngredientViewModel
    {
        public int Id { get; set; }
        public int BatchId { get; set; }
        public int RawMaterialId { get; set; }
        public string MaterialName { get; set; }
        public string MaterialCode { get; set; }
        public string LotNumber { get; set; }
        public decimal QuantityUsed { get; set; }
        public string Unit { get; set; }
        public DateTime UsageTime { get; set; }
        public bool AllergenWarning { get; set; }
        public List<string> Allergens { get; set; } = new List<string>();
    }

    public class TemperatureLogViewModel
    {
        public int Id { get; set; }
        public int BatchId { get; set; }
        public DateTime LogTime { get; set; }
        public decimal Temperature { get; set; }
        public string Unit { get; set; } = "°C";
        public bool IsWithinRange { get; set; }
        public string Status { get; set; }
        public string RecordedBy { get; set; }
    }
}
