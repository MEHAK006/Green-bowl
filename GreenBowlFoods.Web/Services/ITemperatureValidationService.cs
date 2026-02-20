namespace GreenBowlFoods.Web.Services
{
    public class TemperatureValidationResult
    {
        public bool IsValid { get; set; }
        public string TemperatureRange { get; set; }
        public decimal MinTemp { get; set; }
        public decimal MaxTemp { get; set; }
        public decimal ActualTemp { get; set; }
        public string WarningMessage { get; set; }
    }

    public class TemperatureValidator
    {
        // Temperature ranges: Ambient: 10-30°C, Refrigerated: 1-4°C, Frozen: <-18°C
        public const decimal AMBIENT_MIN = 10m;
        public const decimal AMBIENT_MAX = 30m;
        public const decimal REFRIGERATED_MIN = 1m;
        public const decimal REFRIGERATED_MAX = 4m;
        public const decimal FROZEN_MAX = -18m;

        public enum TemperatureType
        {
            Ambient,
            Refrigerated,
            Frozen
        }

        public static TemperatureValidationResult ValidateTemperature(decimal temperature, TemperatureType type)
        {
            var result = new TemperatureValidationResult { ActualTemp = temperature };

            switch (type)
            {
                case TemperatureType.Ambient:
                    result.TemperatureRange = "Ambient";
                    result.MinTemp = AMBIENT_MIN;
                    result.MaxTemp = AMBIENT_MAX;
                    result.IsValid = temperature >= AMBIENT_MIN && temperature <= AMBIENT_MAX;
                    if (!result.IsValid)
                    {
                        result.WarningMessage = $"⚠️ Temperature alert: {temperature}°C is outside ambient range ({AMBIENT_MIN}-{AMBIENT_MAX}°C)";
                    }
                    break;

                case TemperatureType.Refrigerated:
                    result.TemperatureRange = "Refrigerated";
                    result.MinTemp = REFRIGERATED_MIN;
                    result.MaxTemp = REFRIGERATED_MAX;
                    result.IsValid = temperature >= REFRIGERATED_MIN && temperature <= REFRIGERATED_MAX;
                    if (!result.IsValid)
                    {
                        result.WarningMessage = $"⚠️ Temperature alert: {temperature}°C is outside refrigerated range ({REFRIGERATED_MIN}-{REFRIGERATED_MAX}°C)";
                    }
                    break;

                case TemperatureType.Frozen:
                    result.TemperatureRange = "Frozen";
                    result.MaxTemp = FROZEN_MAX;
                    result.IsValid = temperature <= FROZEN_MAX;
                    if (!result.IsValid)
                    {
                        result.WarningMessage = $"⚠️ Temperature alert: {temperature}°C is above frozen range (must be ≤ {FROZEN_MAX}°C)";
                    }
                    break;
            }

            return result;
        }

        public static List<string> GetTemperatureRanges()
        {
            return new List<string>
            {
                $"Ambient: {AMBIENT_MIN}°C - {AMBIENT_MAX}°C",
                $"Refrigerated: {REFRIGERATED_MIN}°C - {REFRIGERATED_MAX}°C",
                $"Frozen: ≤ {FROZEN_MAX}°C"
            };
        }
    }

    public interface ITemperatureValidationService
    {
        TemperatureValidationResult ValidateTemperature(decimal temperature, TemperatureValidator.TemperatureType type);
        List<string> GetTemperatureRanges();
    }

    public class TemperatureValidationService : ITemperatureValidationService
    {
        public TemperatureValidationResult ValidateTemperature(decimal temperature, TemperatureValidator.TemperatureType type)
        {
            return TemperatureValidator.ValidateTemperature(temperature, type);
        }

        public List<string> GetTemperatureRanges()
        {
            return TemperatureValidator.GetTemperatureRanges();
        }
    }
}
