using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GreenBowlFoods.Web.Models
{
    public class QualityViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Batch Number")]
        public string BatchNumber { get; set; }

        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Display(Name = "Test Status")]
        public string TestStatus { get; set; }

        [Display(Name = "Overall Result")]
        public string OverallResult { get; set; } // Pass, Fail, Hold

        // X-Ray Testing
        [Display(Name = "X-Ray Test Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? XRayTestDate { get; set; }

        [Display(Name = "Foreign Object Detection")]
        public bool ForeignObjectDetected { get; set; }

        [Display(Name = "Metal Detection")]
        public bool MetalDetected { get; set; }

        [Display(Name = "Shape/Size Consistency")]
        public bool ShapeConsistent { get; set; }

        [Display(Name = "X-Ray Status")]
        public string XRayStatus { get; set; } // Pass, Fail

        [Display(Name = "X-Ray Technician")]
        public string XRayTechnician { get; set; }

        // Critical Control Points (CCP)
        [Display(Name = "CCP Records")]
        public List<CCPRecordViewModel> CCPRecords { get; set; } = new List<CCPRecordViewModel>();

        // Sensory Quality
        [Display(Name = "Appearance")]
        public string AppearanceRating { get; set; } // Good, Acceptable, Poor

        [Display(Name = "Odor/Aroma")]
        public string OdorRating { get; set; }

        [Display(Name = "Texture")]
        public string TextureRating { get; set; }

        [Display(Name = "Taste")]
        public string TasteRating { get; set; }

        [Display(Name = "Sensory Notes")]
        public string SensoryNotes { get; set; }

        // Microbiological Testing
        [Display(Name = "Microbial Test Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? MicrobialTestDate { get; set; }

        [Display(Name = "Pathogen Screening")]
        public string PathogenScreening { get; set; } // Negative, Positive, Pending

        [Display(Name = "Total Plate Count")]
        public int? TotalPlateCount { get; set; }

        [Display(Name = "Microbial Status")]
        public string MicrobialStatus { get; set; } // Pass, Fail, Pending

        // Allergen Verification
        [Display(Name = "Allergen Labeling Verified")]
        public bool AllergenLabelingVerified { get; set; }

        [Display(Name = "Allergens Present")]
        public string AllergensPresent { get; set; }

        [Display(Name = "Label Accuracy")]
        public bool LabelAccurate { get; set; }

        // Final Approval
        [Display(Name = "QC Approved By")]
        public string ApprovedBy { get; set; }

        [Display(Name = "Approval Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? ApprovalDate { get; set; }

        [Display(Name = "QC Comments")]
        public string QCComments { get; set; }

        [Display(Name = "Hold Reason")]
        public string HoldReason { get; set; }

        [Display(Name = "Hold Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? HoldDate { get; set; }

        [Display(Name = "Release Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Batch Quantity")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal BatchQuantity { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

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

    public class CreateXRayTestViewModel
    {
        [Required]
        public int BatchId { get; set; }

        [Display(Name = "Foreign Object Detected")]
        public bool ForeignObjectDetected { get; set; }

        [Display(Name = "Metal Detected")]
        public bool MetalDetected { get; set; }

        [Display(Name = "Shape/Size Consistent")]
        public bool ShapeConsistent { get; set; }

        [Display(Name = "Test Notes")]
        public string Notes { get; set; }
    }

    public class CreateCCPViewModel
    {
        [Required]
        public int BatchId { get; set; }

        [Required]
        [Display(Name = "CCP Name")]
        public string CCPName { get; set; }

        [Required]
        [Display(Name = "Critical Limit")]
        public string CriticalLimit { get; set; }

        [Required]
        [Display(Name = "Measured Value")]
        public string MeasuredValue { get; set; }

        [Required]
        [Display(Name = "Acceptable")]
        public bool IsAcceptable { get; set; }

        [Display(Name = "Corrective Action")]
        public string CorrectiveAction { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }
    }

    public class CreateSensoryTestViewModel
    {
        [Required]
        public int BatchId { get; set; }

        [Required]
        [Display(Name = "Appearance")]
        public string AppearanceRating { get; set; } // Good, Acceptable, Poor

        [Required]
        [Display(Name = "Odor/Aroma")]
        public string OdorRating { get; set; }

        [Required]
        [Display(Name = "Texture")]
        public string TextureRating { get; set; }

        [Required]
        [Display(Name = "Taste")]
        public string TasteRating { get; set; }

        [Display(Name = "Sensory Tester")]
        public string TesterName { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }
    }

    public class ApproveQualityViewModel
    {
        [Required]
        public int BatchId { get; set; }

        [Required]
        [Display(Name = "Overall Result")]
        public string OverallResult { get; set; } // Pass, Fail, Hold

        [Display(Name = "QC Comments")]
        public string Comments { get; set; }

        [Display(Name = "Hold Reason")]
        public string HoldReason { get; set; }
    }

    public class QualityListViewModel
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int PendingCount { get; set; }
        public int PassCount { get; set; }
        public int FailCount { get; set; }
        public int HoldCount { get; set; }
        public decimal PassRate { get; set; }
        public List<QualityViewModel> Tests { get; set; } = new List<QualityViewModel>();
    }

    public class CCPRecordViewModel
    {
        public int Id { get; set; }
        public int QualityId { get; set; }
        public string CCPName { get; set; }
        public string CriticalLimit { get; set; }
        public string MeasuredValue { get; set; }
        public bool IsAcceptable { get; set; }
        public string Status { get; set; } // Pass, Fail

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime RecordedDate { get; set; }

        public string RecordedBy { get; set; }
        public string CorrectiveAction { get; set; }
        public string Notes { get; set; }
    }

    public class QualityHistoryViewModel
    {
        public int QualityId { get; set; }
        public string BatchNumber { get; set; }
        public string EventType { get; set; }
        public string EventDetails { get; set; }
        public string Result { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime EventDate { get; set; }

        public string RecordedBy { get; set; }
        public string Comments { get; set; }
    }
}
