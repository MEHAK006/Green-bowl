using System;
using System.Globalization;

namespace GreenBowlFoods.Application.Validators
{
    public static class InventoryValidator
    {
        // -------------------------
        // Temperature Validation
        // -------------------------
        public static void ValidateTemperature(decimal? temperature, decimal? minTemp, decimal? maxTemp)
        {
            if (!temperature.HasValue)
                return;

            if (!minTemp.HasValue || !maxTemp.HasValue)
                throw new ValidationException("Temperature limits are not properly configured");

            if (minTemp > maxTemp)
                throw new ValidationException("Invalid temperature range configuration");

            if (temperature < minTemp || temperature > maxTemp)
            {
                throw new ValidationException(
                    $"Temperature {temperature.Value.ToString(CultureInfo.InvariantCulture)}°C " +
                    $"is out of acceptable range ({minTemp}°C - {maxTemp}°C)"
                );
            }
        }

        // -------------------------
        // Quantity Validation
        // -------------------------
        public static void ValidateQuantity(decimal quantity)
        {
            if (quantity <= 0)
            {
                throw new ValidationException("Quantity must be greater than zero");
            }
        }

        // -------------------------
        // Expiry Date Validation
        // -------------------------
        public static void ValidateExpiryDate(DateTime? expiryDate)
        {
            if (!expiryDate.HasValue)
                return;

            // Use UTC consistently
            if (expiryDate.Value.ToUniversalTime() <= DateTime.UtcNow)
            {
                throw new ValidationException("Expiry date must be in the future");
            }
        }

        // -------------------------
        // Lot Number Validation
        // -------------------------
        public static void ValidateLotNumber(string lotNumber)
        {
            if (string.IsNullOrWhiteSpace(lotNumber))
            {
                throw new ValidationException("Lot number is required");
            }

            if (lotNumber.Length < 6)
            {
                throw new ValidationException("Lot number format is invalid");
            }
        }

        // -------------------------
        // FIFO Validation
        // -------------------------
        public static void ValidateFIFOCompliance(DateTime receivedDate, DateTime lastUsedDate)
        {
            /*
             FIFO rule:
             Older stock must be used before newer stock.
             So:
             receivedDate should be <= lastUsedDate
            */

            if (receivedDate > lastUsedDate)
            {
                throw new ValidationException(
                    "FIFO violation: Newer stock is being used before older stock"
                );
            }
        }

        // -------------------------
        // QC Status Validation
        // -------------------------
        public static void ValidateQCStatus(string qcStatus)
        {
            if (string.IsNullOrWhiteSpace(qcStatus))
                throw new ValidationException("QC status is required");

            var validStatuses = new[]
            {
                "Pending",
                "Approved",
                "Rejected",
                "OnHold"
            };

            if (!Array.Exists(validStatuses,
                    s => string.Equals(s, qcStatus, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ValidationException($"Invalid QC status: {qcStatus}");
            }
        }
    }

    // =========================
    // Custom Validation Exception
    // =========================
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
        }

        public ValidationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
