namespace GreenBowlFoods.Web.Services
{
    public class LotNumberValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public string GeneratedLotNumber { get; set; }
        public int SequenceNumber { get; set; }
        public char AlphabeticSuffix { get; set; }
    }

    public class LotNumberValidator
    {
        // Base lot number starts at 145 and increases sequentially
        public const int BASE_LOT_NUMBER = 145;

        /// <summary>
        /// Generates a lot number with base number and alphabetic suffix for batches on the same day
        /// Format: {base_number}{alphabetic_suffix}
        /// Example: 145A, 145B, 145C, etc.
        /// </summary>
        public static LotNumberValidationResult GenerateLotNumber(int daySequence = 1, int batchSequence = 1)
        {
            var result = new LotNumberValidationResult();

            // Calculate the base number for the day (145, 146, 147, etc.)
            int baseNumber = BASE_LOT_NUMBER + (daySequence - 1);
            result.SequenceNumber = baseNumber;

            // Generate alphabetic suffix (A, B, C, ... Z, AA, AB, etc.)
            string suffix = GenerateAlphaSuffix(batchSequence);
            result.AlphabeticSuffix = char.Parse(suffix.Substring(0, 1));

            result.GeneratedLotNumber = $"{baseNumber}{suffix}";
            result.IsValid = true;
            result.Message = $"Lot number generated: {result.GeneratedLotNumber}";

            return result;
        }

        /// <summary>
        /// Generates alphabetic suffix: A, B, C, ..., Z, AA, AB, etc.
        /// </summary>
        private static string GenerateAlphaSuffix(int position)
        {
            if (position <= 0)
                position = 1;

            string result = "";
            position--; // Convert to 0-based indexing

            while (position >= 0)
            {
                result = ((char)('A' + (position % 26))) + result;
                position = (position / 26) - 1;
            }

            return result;
        }

        /// <summary>
        /// Validates that a lot number follows the correct format
        /// </summary>
        public static LotNumberValidationResult ValidateLotNumber(string lotNumber)
        {
            var result = new LotNumberValidationResult { GeneratedLotNumber = lotNumber };

            if (string.IsNullOrWhiteSpace(lotNumber))
            {
                result.IsValid = false;
                result.Message = "❌ Lot number cannot be empty";
                return result;
            }

            // Extract numeric and alphabetic parts
            string numericPart = new string(lotNumber.TakeWhile(char.IsDigit).ToArray());
            string alphaPart = new string(lotNumber.SkipWhile(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(numericPart) || string.IsNullOrEmpty(alphaPart))
            {
                result.IsValid = false;
                result.Message = "❌ Lot number must contain both numeric (base) and alphabetic (suffix) parts. Example: 145A";
                return result;
            }

            if (!int.TryParse(numericPart, out int baseNumber))
            {
                result.IsValid = false;
                result.Message = "❌ Lot number must start with a valid number";
                return result;
            }

            if (baseNumber < BASE_LOT_NUMBER)
            {
                result.IsValid = false;
                result.Message = $"⚠️ Warning: Base number {baseNumber} is below standard starting number {BASE_LOT_NUMBER}";
                return result;
            }

            // Validate alphabetic suffix (should be uppercase letters only)
            if (!alphaPart.All(char.IsUpper))
            {
                result.IsValid = false;
                result.Message = "❌ Lot number suffix must contain only uppercase letters";
                return result;
            }

            result.SequenceNumber = baseNumber;
            result.AlphabeticSuffix = alphaPart[0];
            result.IsValid = true;
            result.Message = $"✓ Valid lot number format: {lotNumber}";

            return result;
        }

        /// <summary>
        /// Gets suggested lot numbers for a given day and number of batches
        /// </summary>
        public static List<string> GetSuggestedLotNumbers(int dayNumber, int batchCount)
        {
            var suggestions = new List<string>();
            int baseNumber = BASE_LOT_NUMBER + (dayNumber - 1);

            for (int i = 1; i <= batchCount; i++)
            {
                string suffix = GenerateAlphaSuffix(i);
                suggestions.Add($"{baseNumber}{suffix}");
            }

            return suggestions;
        }
    }

    public interface ILotNumberGenerationService
    {
        LotNumberValidationResult GenerateLotNumber(int daySequence = 1, int batchSequence = 1);
        LotNumberValidationResult ValidateLotNumber(string lotNumber);
        List<string> GetSuggestedLotNumbers(int dayNumber, int batchCount);
    }

    public class LotNumberGenerationService : ILotNumberGenerationService
    {
        public LotNumberValidationResult GenerateLotNumber(int daySequence = 1, int batchSequence = 1)
        {
            return LotNumberValidator.GenerateLotNumber(daySequence, batchSequence);
        }

        public LotNumberValidationResult ValidateLotNumber(string lotNumber)
        {
            return LotNumberValidator.ValidateLotNumber(lotNumber);
        }

        public List<string> GetSuggestedLotNumbers(int dayNumber, int batchCount)
        {
            return LotNumberValidator.GetSuggestedLotNumbers(dayNumber, batchCount);
        }
    }
}
