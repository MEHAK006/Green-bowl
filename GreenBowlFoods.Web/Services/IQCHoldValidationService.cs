namespace GreenBowlFoods.Web.Services
{
    public class QCHoldValidationResult
    {
        public bool IsValid { get; set; }
        public bool CanUse { get; set; }
        public string Message { get; set; }
        public bool IsOnQCHold { get; set; }
        public DateTime? HoldDate { get; set; }
        public string HoldReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public int DaysOnHold { get; set; }
    }

    public class QCHoldValidator
    {
        /// <summary>
        /// Validates if a material can be used (not on QC hold)
        /// Materials on QC hold cannot be used for production
        /// </summary>
        public static QCHoldValidationResult ValidateMaterialUsage(
            bool isOnQCHold,
            DateTime? holdDate = null,
            string holdReason = null,
            DateTime? expectedReleaseDate = null)
        {
            var result = new QCHoldValidationResult
            {
                IsOnQCHold = isOnQCHold,
                HoldDate = holdDate,
                HoldReason = holdReason ?? "Quality control testing in progress",
                ExpectedReleaseDate = expectedReleaseDate
            };

            if (isOnQCHold)
            {
                result.IsValid = false;
                result.CanUse = false;

                if (holdDate.HasValue)
                {
                    result.DaysOnHold = (int)(DateTime.Now - holdDate.Value).TotalDays;
                }

                string releaseInfo = expectedReleaseDate.HasValue
                    ? $" Expected release: {expectedReleaseDate:MM/dd/yyyy}"
                    : " No release date specified yet";

                result.Message = $"❌ BLOCKED: Material is on QC Hold. " +
                                $"Reason: {result.HoldReason}." +
                                $" On hold for {result.DaysOnHold} day(s).{releaseInfo} " +
                                "Material cannot be used until QC hold is released.";
            }
            else
            {
                result.IsValid = true;
                result.CanUse = true;
                result.Message = "✓ Material cleared for use. No QC hold.";
            }

            return result;
        }

        /// <summary>
        /// Validates if a lot on QC hold should be released
        /// </summary>
        public static QCHoldValidationResult ValidateQCHoldRelease(
            bool isOnQCHold,
            string releaseReason,
            DateTime? holdDate = null)
        {
            var result = new QCHoldValidationResult
            {
                IsOnQCHold = isOnQCHold,
                HoldDate = holdDate,
                HoldReason = releaseReason
            };

            if (!isOnQCHold)
            {
                result.IsValid = false;
                result.Message = "❌ Cannot release: Material is not on QC hold.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(releaseReason))
            {
                result.IsValid = false;
                result.Message = "❌ Cannot release: Release reason must be provided.";
                return result;
            }

            result.IsValid = true;
            result.CanUse = true;
            result.Message = $"✓ QC hold released. Reason: {releaseReason}. Material is now available for use.";

            return result;
        }

        /// <summary>
        /// Places a material on QC hold with reason and expected resolution date
        /// </summary>
        public static QCHoldValidationResult PlaceOnQCHold(
            string holdReason,
            DateTime? expectedReleaseDate = null)
        {
            var result = new QCHoldValidationResult
            {
                IsOnQCHold = true,
                IsValid = true,
                CanUse = false,
                HoldDate = DateTime.Now,
                HoldReason = holdReason,
                ExpectedReleaseDate = expectedReleaseDate
            };

            string releaseInfo = expectedReleaseDate.HasValue
                ? $" Expected to be released by {expectedReleaseDate:MM/dd/yyyy}"
                : " No release date scheduled yet";

            result.Message = $"⚠️ Material placed on QC hold. Reason: {holdReason}.{releaseInfo}. " +
                            "Material cannot be used until QC approval.";

            return result;
        }

        /// <summary>
        /// Gets warning if material is about to exceed QC hold duration
        /// </summary>
        public static string GetQCHoldWarning(DateTime holdDate, int warningThresholdDays = 5)
        {
            var daysOnHold = (int)(DateTime.Now - holdDate).TotalDays;

            if (daysOnHold > warningThresholdDays)
            {
                return $"⚠️ URGENT: Material has been on QC hold for {daysOnHold} days. " +
                       "Investigation required if still unresolved.";
            }

            return null;
        }

        /// <summary>
        /// Gets the status of materials (counts on hold vs available)
        /// </summary>
        public static string GetQCHoldStatus(int totalMaterials, int onHoldCount)
        {
            int availableCount = totalMaterials - onHoldCount;
            var percentage = (onHoldCount * 100) / Math.Max(1, totalMaterials);

            if (onHoldCount == 0)
            {
                return $"✓ All {totalMaterials} materials available. No QC holds.";
            }

            return $"⚠️ {onHoldCount} of {totalMaterials} materials on QC hold ({percentage}%). " +
                   $"{availableCount} materials available.";
        }

        /// <summary>
        /// Validates lot availability considering QC holds
        /// </summary>
        public static QCHoldValidationResult ValidateLotAvailability(
            string lotNumber,
            decimal quantityNeeded,
            decimal quantityAvailable,
            bool isOnQCHold,
            DateTime? holdDate = null)
        {
            var result = new QCHoldValidationResult
            {
                IsOnQCHold = isOnQCHold,
                HoldDate = holdDate
            };

            // Check for QC hold first
            if (isOnQCHold)
            {
                result.IsValid = false;
                result.CanUse = false;
                result.Message = $"❌ Lot {lotNumber}: Cannot use - Material is on QC hold. " +
                                $"Needed: {quantityNeeded} units, Available: {quantityAvailable} units. " +
                                "QC approval required before use.";
                return result;
            }

            // Check quantity
            if (quantityAvailable < quantityNeeded)
            {
                result.IsValid = false;
                result.CanUse = false;
                result.Message = $"❌ Lot {lotNumber}: Insufficient quantity. " +
                                $"Needed: {quantityNeeded} units, Available: {quantityAvailable} units.";
                return result;
            }

            result.IsValid = true;
            result.CanUse = true;
            result.Message = $"✓ Lot {lotNumber}: Available and cleared for use. " +
                            $"Using {quantityNeeded} of {quantityAvailable} units.";

            return result;
        }
    }

    public interface IQCHoldValidationService
    {
        QCHoldValidationResult ValidateMaterialUsage(
            bool isOnQCHold,
            DateTime? holdDate = null,
            string holdReason = null,
            DateTime? expectedReleaseDate = null);

        QCHoldValidationResult ValidateQCHoldRelease(
            bool isOnQCHold,
            string releaseReason,
            DateTime? holdDate = null);

        QCHoldValidationResult PlaceOnQCHold(
            string holdReason,
            DateTime? expectedReleaseDate = null);

        string GetQCHoldWarning(DateTime holdDate, int warningThresholdDays = 5);

        string GetQCHoldStatus(int totalMaterials, int onHoldCount);

        QCHoldValidationResult ValidateLotAvailability(
            string lotNumber,
            decimal quantityNeeded,
            decimal quantityAvailable,
            bool isOnQCHold,
            DateTime? holdDate = null);
    }

    public class QCHoldValidationService : IQCHoldValidationService
    {
        public QCHoldValidationResult ValidateMaterialUsage(
            bool isOnQCHold,
            DateTime? holdDate = null,
            string holdReason = null,
            DateTime? expectedReleaseDate = null)
        {
            return QCHoldValidator.ValidateMaterialUsage(isOnQCHold, holdDate, holdReason, expectedReleaseDate);
        }

        public QCHoldValidationResult ValidateQCHoldRelease(
            bool isOnQCHold,
            string releaseReason,
            DateTime? holdDate = null)
        {
            return QCHoldValidator.ValidateQCHoldRelease(isOnQCHold, releaseReason, holdDate);
        }

        public QCHoldValidationResult PlaceOnQCHold(
            string holdReason,
            DateTime? expectedReleaseDate = null)
        {
            return QCHoldValidator.PlaceOnQCHold(holdReason, expectedReleaseDate);
        }

        public string GetQCHoldWarning(DateTime holdDate, int warningThresholdDays = 5)
        {
            return QCHoldValidator.GetQCHoldWarning(holdDate, warningThresholdDays);
        }

        public string GetQCHoldStatus(int totalMaterials, int onHoldCount)
        {
            return QCHoldValidator.GetQCHoldStatus(totalMaterials, onHoldCount);
        }

        public QCHoldValidationResult ValidateLotAvailability(
            string lotNumber,
            decimal quantityNeeded,
            decimal quantityAvailable,
            bool isOnQCHold,
            DateTime? holdDate = null)
        {
            return QCHoldValidator.ValidateLotAvailability(
                lotNumber,
                quantityNeeded,
                quantityAvailable,
                isOnQCHold,
                holdDate);
        }
    }
}
