namespace GreenBowlFoods.Web.Services
{
    public enum XRayIndicator
    {
        Indicator1_2mm,   // 1.2mm indicator
        Indicator1_5mm,   // 1.5mm indicator
        Indicator2_0mm    // 2.0mm indicator
    }

    public class XRayIndicatorResult
    {
        public XRayIndicator Indicator { get; set; }
        public bool IsPassed { get; set; }
        public DateTime TestTime { get; set; }
    }

    public class XRayTestingValidationResult
    {
        public bool IsValid { get; set; }
        public bool AllIndicatorsPassed { get; set; }
        public int PassedIndicators { get; set; }
        public int TotalIndicators { get; set; }
        public List<XRayIndicatorResult> IndicatorResults { get; set; }
        public string Message { get; set; }
        public DateTime LastTestTime { get; set; }
        public bool RequiresRetesting { get; set; }
        public string FailedIndicators { get; set; }

        public XRayTestingValidationResult()
        {
            IndicatorResults = new List<XRayIndicatorResult>();
            TotalIndicators = 3;
            LastTestTime = DateTime.Now;
        }
    }

    public class XRayTestingValidator
    {
        // X-Ray testing must be performed every hour
        public const int TEST_FREQUENCY_HOURS = 1;

        // All three indicators must pass
        public static readonly XRayIndicator[] REQUIRED_INDICATORS = new[]
        {
            XRayIndicator.Indicator1_2mm,
            XRayIndicator.Indicator1_5mm,
            XRayIndicator.Indicator2_0mm
        };

        /// <summary>
        /// Validates X-Ray test results. All three indicators must pass.
        /// Returns failure if any indicator fails.
        /// </summary>
        public static XRayTestingValidationResult ValidateXRayTest(
            bool indicator1_2mmPassed,
            bool indicator1_5mmPassed,
            bool indicator2_0mmPassed,
            DateTime testTime)
        {
            var result = new XRayTestingValidationResult { LastTestTime = testTime };

            // Record individual results
            result.IndicatorResults = new List<XRayIndicatorResult>
            {
                new XRayIndicatorResult
                {
                    Indicator = XRayIndicator.Indicator1_2mm,
                    IsPassed = indicator1_2mmPassed,
                    TestTime = testTime
                },
                new XRayIndicatorResult
                {
                    Indicator = XRayIndicator.Indicator1_5mm,
                    IsPassed = indicator1_5mmPassed,
                    TestTime = testTime
                },
                new XRayIndicatorResult
                {
                    Indicator = XRayIndicator.Indicator2_0mm,
                    IsPassed = indicator2_0mmPassed,
                    TestTime = testTime
                }
            };

            result.PassedIndicators = result.IndicatorResults.Count(r => r.IsPassed);
            result.AllIndicatorsPassed = result.IndicatorResults.All(r => r.IsPassed);
            result.IsValid = result.AllIndicatorsPassed;

            // Generate message and failed indicator list
            if (result.AllIndicatorsPassed)
            {
                result.Message = "✓ All X-Ray indicators (1.2mm, 1.5mm, 2.0mm) passed. Material approved for use.";
                result.RequiresRetesting = false;
            }
            else
            {
                var failedIndicators = result.IndicatorResults
                    .Where(r => !r.IsPassed)
                    .Select(r => GetIndicatorDisplay(r.Indicator))
                    .ToList();

                result.FailedIndicators = string.Join(", ", failedIndicators);
                result.Message = $"❌ X-Ray test failed! Failed indicators: {result.FailedIndicators}. " +
                                $"All 3 indicators (1.2mm, 1.5mm, 2.0mm) must pass. Material cannot be used.";
                result.RequiresRetesting = true;
            }

            return result;
        }

        /// <summary>
        /// Checks if X-Ray testing is due (based on last test time)
        /// </summary>
        public static bool IsXRayTestingDue(DateTime lastTestTime)
        {
            var timeSinceLastTest = DateTime.Now - lastTestTime;
            return timeSinceLastTest.TotalHours >= TEST_FREQUENCY_HOURS;
        }

        /// <summary>
        /// Gets hours remaining until next X-Ray test is due
        /// </summary>
        public static double GetHoursUntilNextTest(DateTime lastTestTime)
        {
            var timeSinceLastTest = DateTime.Now - lastTestTime;
            var hoursRemaining = TEST_FREQUENCY_HOURS - timeSinceLastTest.TotalHours;
            return Math.Max(0, hoursRemaining);
        }

        /// <summary>
        /// Gets a user-friendly display of the indicator
        /// </summary>
        public static string GetIndicatorDisplay(XRayIndicator indicator)
        {
            return indicator switch
            {
                XRayIndicator.Indicator1_2mm => "1.2mm indicator",
                XRayIndicator.Indicator1_5mm => "1.5mm indicator",
                XRayIndicator.Indicator2_0mm => "2.0mm indicator",
                _ => "Unknown indicator"
            };
        }

        /// <summary>
        /// Gets all required indicators that must be tested
        /// </summary>
        public static List<string> GetRequiredIndicatorsList()
        {
            return new List<string>
            {
                "1.2mm indicator - Required",
                "1.5mm indicator - Required",
                "2.0mm indicator - Required"
            };
        }
    }

    public interface IXRayTestingValidationService
    {
        XRayTestingValidationResult ValidateXRayTest(
            bool indicator1_2mmPassed,
            bool indicator1_5mmPassed,
            bool indicator2_0mmPassed,
            DateTime testTime);
        bool IsXRayTestingDue(DateTime lastTestTime);
        double GetHoursUntilNextTest(DateTime lastTestTime);
        List<string> GetRequiredIndicatorsList();
    }

    public class XRayTestingValidationService : IXRayTestingValidationService
    {
        public XRayTestingValidationResult ValidateXRayTest(
            bool indicator1_2mmPassed,
            bool indicator1_5mmPassed,
            bool indicator2_0mmPassed,
            DateTime testTime)
        {
            return XRayTestingValidator.ValidateXRayTest(
                indicator1_2mmPassed,
                indicator1_5mmPassed,
                indicator2_0mmPassed,
                testTime);
        }

        public bool IsXRayTestingDue(DateTime lastTestTime)
        {
            return XRayTestingValidator.IsXRayTestingDue(lastTestTime);
        }

        public double GetHoursUntilNextTest(DateTime lastTestTime)
        {
            return XRayTestingValidator.GetHoursUntilNextTest(lastTestTime);
        }

        public List<string> GetRequiredIndicatorsList()
        {
            return XRayTestingValidator.GetRequiredIndicatorsList();
        }
    }
}
