namespace GreenBowlFoods.Web.Services
{
    public enum AllergenType
    {
        Peanuts,
        TreeNuts,
        Milk,
        Eggs,
        Fish,
        Crustaceans,
        Mollusks,
        Wheat,
        Soy,
        Sesame,
        Mustard,
        Celery,
        Sulfites,
        Lupin,
        Gluten,
        None
    }

    public class AllergenInfo
    {
        public AllergenType AllergenType { get; set; }
        public string AllergenName { get; set; }
        public bool IsPresent { get; set; }
        public string SourceDescription { get; set; } // e.g., "Found in wheat flour ingredient"
    }

    public class TraceabilityAllergenRecord
    {
        public string LotNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<AllergenInfo> Allergens { get; set; }
        public string RawMaterialSource { get; set; }
        public string FinishedProductName { get; set; }
        public string CustomerName { get; set; }
    }

    public class AllergenTrackingValidationResult
    {
        public bool IsValid { get; set; }
        public bool IsCompliant { get; set; }
        public string Message { get; set; }
        public List<AllergenInfo> DetectedAllergens { get; set; }
        public bool HasAllergens { get; set; }
        public string AllergenLabel { get; set; } // For product labeling
        public List<string> CautionaryStatements { get; set; }

        public AllergenTrackingValidationResult()
        {
            DetectedAllergens = new List<AllergenInfo>();
            CautionaryStatements = new List<string>();
        }
    }

    public class AllergenTrackingValidator
    {
        // Standard allergen display names
        private static readonly Dictionary<AllergenType, string> AllergenDisplayNames = new()
        {
            { AllergenType.Peanuts, "Peanuts" },
            { AllergenType.TreeNuts, "Tree Nuts" },
            { AllergenType.Milk, "Milk" },
            { AllergenType.Eggs, "Eggs" },
            { AllergenType.Fish, "Fish" },
            { AllergenType.Crustaceans, "Crustaceans" },
            { AllergenType.Mollusks, "Mollusks" },
            { AllergenType.Wheat, "Wheat" },
            { AllergenType.Soy, "Soy" },
            { AllergenType.Sesame, "Sesame" },
            { AllergenType.Mustard, "Mustard" },
            { AllergenType.Celery, "Celery" },
            { AllergenType.Sulfites, "Sulfites" },
            { AllergenType.Lupin, "Lupin" },
            { AllergenType.Gluten, "Gluten" },
        };

        /// <summary>
        /// Validates and tracks allergens in a lot from ingredient to finished product
        /// </summary>
        public static AllergenTrackingValidationResult ValidateAllergenContent(
            List<AllergenType> detectedAllergens,
            string lotNumber)
        {
            var result = new AllergenTrackingValidationResult { IsValid = true };

            if (detectedAllergens == null || detectedAllergens.Count == 0)
            {
                result.HasAllergens = false;
                result.AllergenLabel = "Allergen Free";
                result.Message = $"✓ Lot {lotNumber}: No allergens detected. Safe for all customers.";
                return result;
            }

            result.HasAllergens = true;

            // Build allergen list
            foreach (var allergen in detectedAllergens)
            {
                if (allergen != AllergenType.None)
                {
                    result.DetectedAllergens.Add(new AllergenInfo
                    {
                        AllergenType = allergen,
                        AllergenName = GetAllergenDisplayName(allergen),
                        IsPresent = true
                    });
                }
            }

            // Generate allergen label for product
            var allergenNames = result.DetectedAllergens.Select(a => a.AllergenName).ToList();
            result.AllergenLabel = "Contains: " + string.Join(", ", allergenNames);

            // Generate cautionary statements
            result.CautionaryStatements = GenerateCautionaryStatements(result.DetectedAllergens);

            result.Message = $"⚠️ Lot {lotNumber}: Contains {result.DetectedAllergens.Count} allergen(s). " +
                            $"Product label: {result.AllergenLabel}. " +
                            "Ensure proper segregation and labeling.";

            return result;
        }

        /// <summary>
        /// Checks if a material can be combined based on allergen compatibility
        /// </summary>
        public static AllergenTrackingValidationResult ValidateAllergenCompatibility(
            List<AllergenType> material1Allergens,
            List<AllergenType> material2Allergens)
        {
            var result = new AllergenTrackingValidationResult { IsValid = true };

            if (material1Allergens == null) material1Allergens = new List<AllergenType>();
            if (material2Allergens == null) material2Allergens = new List<AllergenType>();

            // Check for common allergens
            var commonAllergens = material1Allergens
                .Where(a => material2Allergens.Contains(a))
                .Distinct()
                .ToList();

            if (commonAllergens.Count == 0)
            {
                result.Message = "✓ Materials are allergen-compatible. Can be combined without restriction.";
                return result;
            }

            // If combining with same allergens, it's okay
            result.IsValid = true;
            var commonAllergenNames = commonAllergens
                .Select(GetAllergenDisplayName)
                .ToList();

            result.Message = $"✓ Both materials contain the same allergen(s): {string.Join(", ", commonAllergenNames)}. " +
                            "Can be safely combined.";

            return result;
        }

        /// <summary>
        /// Creates a traceability record for an allergen lot
        /// Tracks from raw material through to customer
        /// </summary>
        public static TraceabilityAllergenRecord CreateAllergenTraceabilityRecord(
            string lotNumber,
            string rawMaterialSource,
            string productName,
            List<AllergenType> allergens,
            string customerName = null)
        {
            return new TraceabilityAllergenRecord
            {
                LotNumber = lotNumber,
                CreatedDate = DateTime.Now,
                RawMaterialSource = rawMaterialSource,
                FinishedProductName = productName,
                CustomerName = customerName ?? "Wholesale",
                Allergens = allergens
                    .Where(a => a != AllergenType.None)
                    .Select(a => new AllergenInfo
                    {
                        AllergenType = a,
                        AllergenName = GetAllergenDisplayName(a),
                        IsPresent = true
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// Gets display name for allergen type
        /// </summary>
        public static string GetAllergenDisplayName(AllergenType allergen)
        {
            return AllergenDisplayNames.TryGetValue(allergen, out var name) ? name : allergen.ToString();
        }

        /// <summary>
        /// Generates cautionary statements based on allergens
        /// </summary>
        private static List<string> GenerateCautionaryStatements(List<AllergenInfo> allergens)
        {
            var statements = new List<string>();

            if (allergens.Any(a => a.AllergenType == AllergenType.TreeNuts ||
                                  a.AllergenType == AllergenType.Peanuts))
            {
                statements.Add("May contain traces of nuts.");
            }

            if (allergens.Any(a => a.AllergenType == AllergenType.Milk ||
                                  a.AllergenType == AllergenType.Eggs))
            {
                statements.Add("Contains dairy/egg products.");
            }

            if (allergens.Any(a => a.AllergenType == AllergenType.Wheat ||
                                  a.AllergenType == AllergenType.Gluten))
            {
                statements.Add("Contains gluten.");
            }

            if (allergens.Any(a => a.AllergenType == AllergenType.Fish ||
                                  a.AllergenType == AllergenType.Crustaceans ||
                                  a.AllergenType == AllergenType.Mollusks))
            {
                statements.Add("Produced in a facility that handles seafood.");
            }

            if (allergens.Any(a => a.AllergenType == AllergenType.Soy))
            {
                statements.Add("Contains soy.");
            }

            if (allergens.Any(a => a.AllergenType == AllergenType.Sulfites))
            {
                statements.Add("Contains sulfites.");
            }

            return statements;
        }

        /// <summary>
        /// Gets all common allergen types for display/selection
        /// </summary>
        public static List<string> GetCommonAllergenList()
        {
            return new List<string>
            {
                "Peanuts",
                "Tree Nuts",
                "Milk",
                "Eggs",
                "Fish",
                "Crustaceans",
                "Mollusks",
                "Wheat",
                "Soy",
                "Sesame",
                "Mustard",
                "Celery",
                "Sulfites",
                "Lupin",
                "Gluten"
            };
        }

        /// <summary>
        /// Gets major allergen alert threshold
        /// Lists allergens requiring explicit labeling
        /// </summary>
        public static List<string> GetMajorAllergens()
        {
            return new List<string>
            {
                "Peanuts",
                "Tree Nuts",
                "Milk",
                "Eggs",
                "Fish",
                "Wheat",
                "Soy"
            };
        }
    }

    public interface IAllergenTrackingService
    {
        AllergenTrackingValidationResult ValidateAllergenContent(
            List<AllergenType> detectedAllergens,
            string lotNumber);

        AllergenTrackingValidationResult ValidateAllergenCompatibility(
            List<AllergenType> material1Allergens,
            List<AllergenType> material2Allergens);

        TraceabilityAllergenRecord CreateAllergenTraceabilityRecord(
            string lotNumber,
            string rawMaterialSource,
            string productName,
            List<AllergenType> allergens,
            string customerName = null);

        string GetAllergenDisplayName(AllergenType allergen);
        List<string> GetCommonAllergenList();
        List<string> GetMajorAllergens();
    }

    public class AllergenTrackingService : IAllergenTrackingService
    {
        public AllergenTrackingValidationResult ValidateAllergenContent(
            List<AllergenType> detectedAllergens,
            string lotNumber)
        {
            return AllergenTrackingValidator.ValidateAllergenContent(detectedAllergens, lotNumber);
        }

        public AllergenTrackingValidationResult ValidateAllergenCompatibility(
            List<AllergenType> material1Allergens,
            List<AllergenType> material2Allergens)
        {
            return AllergenTrackingValidator.ValidateAllergenCompatibility(
                material1Allergens,
                material2Allergens);
        }

        public TraceabilityAllergenRecord CreateAllergenTraceabilityRecord(
            string lotNumber,
            string rawMaterialSource,
            string productName,
            List<AllergenType> allergens,
            string customerName = null)
        {
            return AllergenTrackingValidator.CreateAllergenTraceabilityRecord(
                lotNumber,
                rawMaterialSource,
                productName,
                allergens,
                customerName);
        }

        public string GetAllergenDisplayName(AllergenType allergen)
        {
            return AllergenTrackingValidator.GetAllergenDisplayName(allergen);
        }

        public List<string> GetCommonAllergenList()
        {
            return AllergenTrackingValidator.GetCommonAllergenList();
        }

        public List<string> GetMajorAllergens()
        {
            return AllergenTrackingValidator.GetMajorAllergens();
        }
    }
}
