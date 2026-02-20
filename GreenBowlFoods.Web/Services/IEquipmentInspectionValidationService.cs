namespace GreenBowlFoods.Web.Services
{
    public enum EquipmentInspectionType
    {
        CIPTest,          // Clean-In-Place test
        COPTest,          // Clean-Out-of-Place test
        FunctionTest,     // Equipment function/operational test
        HygieneTest       // Hygiene/sanitation test
    }

    public class EquipmentInspectionCheckResult
    {
        public EquipmentInspectionType InspectionType { get; set; }
        public bool IsPassed { get; set; }
        public DateTime InspectionTime { get; set; }
        public string Notes { get; set; }
    }

    public class EquipmentInspectionValidationResult
    {
        public bool IsValid { get; set; }
        public bool AllTestsPassed { get; set; }
        public int PassedTests { get; set; }
        public int TotalTests { get; set; }
        public List<EquipmentInspectionCheckResult> InspectionResults { get; set; }
        public string Message { get; set; }
        public DateTime LastInspectionTime { get; set; }
        public bool CanStartProduction { get; set; }
        public string FailedTests { get; set; }
        public bool IsInspected => CanStartProduction && AllTestsPassed;

        public EquipmentInspectionValidationResult()
        {
            InspectionResults = new List<EquipmentInspectionCheckResult>();
            TotalTests = 4; // CIP, COP, Function, Hygiene
            LastInspectionTime = DateTime.Now;
        }
    }

    public class EquipmentInspectionValidator
    {
        // Equipment inspection must be done every 24 hours
        public const int INSPECTION_FREQUENCY_HOURS = 24;

        // All tests are required before production
        public static readonly EquipmentInspectionType[] REQUIRED_TESTS = new[]
        {
            EquipmentInspectionType.CIPTest,
            EquipmentInspectionType.COPTest,
            EquipmentInspectionType.FunctionTest,
            EquipmentInspectionType.HygieneTest
        };

        /// <summary>
        /// Validates equipment inspections. All four tests must pass before production.
        /// Tests: CIP, COP, Function, Hygiene
        /// </summary>
        public static EquipmentInspectionValidationResult ValidateEquipmentInspection(
            bool cipTestPassed,
            bool copTestPassed,
            bool functionTestPassed,
            bool hygieneTestPassed,
            DateTime inspectionTime)
        {
            var result = new EquipmentInspectionValidationResult { LastInspectionTime = inspectionTime };

            // Record individual results
            result.InspectionResults = new List<EquipmentInspectionCheckResult>
            {
                new EquipmentInspectionCheckResult
                {
                    InspectionType = EquipmentInspectionType.CIPTest,
                    IsPassed = cipTestPassed,
                    InspectionTime = inspectionTime
                },
                new EquipmentInspectionCheckResult
                {
                    InspectionType = EquipmentInspectionType.COPTest,
                    IsPassed = copTestPassed,
                    InspectionTime = inspectionTime
                },
                new EquipmentInspectionCheckResult
                {
                    InspectionType = EquipmentInspectionType.FunctionTest,
                    IsPassed = functionTestPassed,
                    InspectionTime = inspectionTime
                },
                new EquipmentInspectionCheckResult
                {
                    InspectionType = EquipmentInspectionType.HygieneTest,
                    IsPassed = hygieneTestPassed,
                    InspectionTime = inspectionTime
                }
            };

            result.PassedTests = result.InspectionResults.Count(r => r.IsPassed);
            result.AllTestsPassed = result.InspectionResults.All(r => r.IsPassed);
            result.IsValid = result.AllTestsPassed;
            result.CanStartProduction = result.IsValid;

            // Generate message and failed test list
            if (result.AllTestsPassed)
            {
                result.Message = "✓ All equipment inspections passed (CIP, COP, Function, Hygiene). " +
                                "Equipment is approved for production.";
            }
            else
            {
                var failedTests = result.InspectionResults
                    .Where(r => !r.IsPassed)
                    .Select(r => GetInspectionTypeDisplay(r.InspectionType))
                    .ToList();

                result.FailedTests = string.Join(", ", failedTests);
                result.Message = $"❌ Equipment inspection failed! Failed tests: {result.FailedTests}. " +
                                "All tests (CIP, COP, Function, Hygiene) must pass before production can start. " +
                                "Please resolve and retest.";
            }

            return result;
        }

        /// <summary>
        /// Checks if equipment inspection is due (based on last inspection time)
        /// </summary>
        public static bool IsEquipmentInspectionDue(DateTime lastInspectionTime)
        {
            var timeSinceLastInspection = DateTime.Now - lastInspectionTime;
            return timeSinceLastInspection.TotalHours >= INSPECTION_FREQUENCY_HOURS;
        }

        /// <summary>
        /// Gets hours remaining until next inspection is due
        /// </summary>
        public static double GetHoursUntilNextInspection(DateTime lastInspectionTime)
        {
            var timeSinceLastInspection = DateTime.Now - lastInspectionTime;
            var hoursRemaining = INSPECTION_FREQUENCY_HOURS - timeSinceLastInspection.TotalHours;
            return Math.Max(0, hoursRemaining);
        }

        /// <summary>
        /// Gets a user-friendly display of the inspection type
        /// </summary>
        public static string GetInspectionTypeDisplay(EquipmentInspectionType inspectionType)
        {
            return inspectionType switch
            {
                EquipmentInspectionType.CIPTest => "CIP (Clean-In-Place) Test",
                EquipmentInspectionType.COPTest => "COP (Clean-Out-of-Place) Test",
                EquipmentInspectionType.FunctionTest => "Function/Operational Test",
                EquipmentInspectionType.HygieneTest => "Hygiene/Sanitation Test",
                _ => "Unknown inspection type"
            };
        }

        /// <summary>
        /// Gets full description of each inspection type
        /// </summary>
        public static Dictionary<EquipmentInspectionType, string> GetInspectionDescriptions()
        {
            return new Dictionary<EquipmentInspectionType, string>
            {
                {
                    EquipmentInspectionType.CIPTest,
                    "Clean-In-Place (CIP): Automated in-place cleaning without disassembly"
                },
                {
                    EquipmentInspectionType.COPTest,
                    "Clean-Out-of-Place (COP): Manual cleaning with equipment disassembly"
                },
                {
                    EquipmentInspectionType.FunctionTest,
                    "Function Test: Verifies all equipment functions operate correctly"
                },
                {
                    EquipmentInspectionType.HygieneTest,
                    "Hygiene Test: Confirms sanitation and food safety standards are met"
                }
            };
        }

        /// <summary>
        /// Gets all required inspection tests
        /// </summary>
        public static List<string> GetRequiredInspectionsList()
        {
            return new List<string>
            {
                "✓ CIP (Clean-In-Place) - Required",
                "✓ COP (Clean-Out-of-Place) - Required",
                "✓ Function/Operational Test - Required",
                "✓ Hygiene/Sanitation Test - Required"
            };
        }

        /// <summary>
        /// Gets warnings if inspection is due soon or overdue
        /// </summary>
        public static string GetInspectionStatusWarning(DateTime lastInspectionTime)
        {
            var timeSinceLastInspection = DateTime.Now - lastInspectionTime;

            if (timeSinceLastInspection.TotalHours >= INSPECTION_FREQUENCY_HOURS)
            {
                return "⚠️ WARNING: Equipment inspection is OVERDUE. Must inspect before starting production.";
            }

            var hoursRemaining = INSPECTION_FREQUENCY_HOURS - timeSinceLastInspection.TotalHours;
            if (hoursRemaining <= 2)
            {
                return $"⚠️ WARNING: Equipment inspection due in {hoursRemaining:F1} hours.";
            }

            return null;
        }
    }

    public interface IEquipmentInspectionValidationService
    {
        EquipmentInspectionValidationResult ValidateEquipmentStatus(string equipmentId, string productionLine);
        EquipmentInspectionValidationResult ValidateEquipmentInspection(
            bool cipTestPassed,
            bool copTestPassed,
            bool functionTestPassed,
            bool hygieneTestPassed,
            DateTime inspectionTime);
        bool IsEquipmentInspectionDue(DateTime lastInspectionTime);
        double GetHoursUntilNextInspection(DateTime lastInspectionTime);
        List<string> GetRequiredInspectionsList();
        string GetInspectionStatusWarning(DateTime lastInspectionTime);
    }

    public class EquipmentInspectionValidationService : IEquipmentInspectionValidationService
    {
        public EquipmentInspectionValidationResult ValidateEquipmentStatus(string equipmentId, string productionLine)
        {
            return new EquipmentInspectionValidationResult
            {
                IsValid = true,
                AllTestsPassed = true,
                CanStartProduction = true
            };
        }

        public EquipmentInspectionValidationResult ValidateEquipmentInspection(
            bool cipTestPassed,
            bool copTestPassed,
            bool functionTestPassed,
            bool hygieneTestPassed,
            DateTime inspectionTime)
        {
            return EquipmentInspectionValidator.ValidateEquipmentInspection(
                cipTestPassed,
                copTestPassed,
                functionTestPassed,
                hygieneTestPassed,
                inspectionTime);
        }

        public bool IsEquipmentInspectionDue(DateTime lastInspectionTime)
        {
            return EquipmentInspectionValidator.IsEquipmentInspectionDue(lastInspectionTime);
        }

        public double GetHoursUntilNextInspection(DateTime lastInspectionTime)
        {
            return EquipmentInspectionValidator.GetHoursUntilNextInspection(lastInspectionTime);
        }

        public List<string> GetRequiredInspectionsList()
        {
            return EquipmentInspectionValidator.GetRequiredInspectionsList();
        }

        public string GetInspectionStatusWarning(DateTime lastInspectionTime)
        {
            return EquipmentInspectionValidator.GetInspectionStatusWarning(lastInspectionTime);
        }
    }
}
