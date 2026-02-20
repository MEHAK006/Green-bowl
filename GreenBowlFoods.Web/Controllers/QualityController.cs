using GreenBowlFoods.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class QualityController : Controller
    {
        private readonly IQualityApiService _qualityApiService;
        private readonly IProductionApiService _productionApiService;
        private readonly IXRayTestingValidationService _xrayService;
        private readonly IAllergenTrackingService _allergenService;
        private readonly ITemperatureValidationService _temperatureService;
        private readonly ILogger<QualityController> _logger;

        public QualityController(
            IQualityApiService qualityApiService,
            IProductionApiService productionApiService,
            IXRayTestingValidationService xrayService,
            IAllergenTrackingService allergenService,
            ITemperatureValidationService temperatureService,
            ILogger<QualityController> logger)
        {
            _qualityApiService = qualityApiService;
            _productionApiService = productionApiService;
            _xrayService = xrayService;
            _allergenService = allergenService;
            _temperatureService = temperatureService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string search = "", string status = "")
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var tests = await _qualityApiService.GetQualityTests(jwtToken, page, search, status);

                if (tests == null)
                    tests = new List<QualityViewModel>();

                var listViewModel = new QualityListViewModel
                {
                    PageNumber = page,
                    PageSize = 20,
                    TotalCount = tests.Count,
                    Tests = tests.ToList(),
                    PendingCount = tests.Count(x => x.TestStatus == "Pending"),
                    PassCount = tests.Count(x => x.OverallResult == "Pass"),
                    FailCount = tests.Count(x => x.OverallResult == "Fail"),
                    HoldCount = tests.Count(x => x.OverallResult == "Hold"),
                    PassRate = tests.Count > 0 ? (tests.Count(x => x.OverallResult == "Pass") * 100m / tests.Count) : 0
                };

                return View(listViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading quality tests: {ex.Message}");
                TempData["Error"] = "Error loading quality tests.";
                return View(new QualityListViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var quality = await _qualityApiService.GetQualityDetails(id, jwtToken);

                if (quality == null)
                {
                    TempData["Error"] = "Quality record not found.";
                    return RedirectToAction(nameof(Index));
                }

                // X-Ray validation display
                if (quality.XRayTestDate.HasValue)
                {
                    var xrayValidation = _xrayService.ValidateXRayTest(
                        !quality.ForeignObjectDetected,
                        !quality.MetalDetected,
                        quality.ShapeConsistent,
                        quality.XRayTestDate ?? DateTime.UtcNow
                    );


                    ViewBag.XRayValidation = xrayValidation.IsValid ? "Passed" : "Failed";
                    ViewBag.XRayMessage = xrayValidation.Message;
                }

                // Allergen verification
                if (!string.IsNullOrEmpty(quality.AllergensPresent))
                {
                    var allergenStrings = quality.AllergensPresent.Split(',').Select(s => s.Trim()).ToList();
                    var allergens = ParseAllergenStrings(allergenStrings);
                    var allergenInfo = _allergenService.ValidateAllergenContent(allergens, quality.BatchNumber);
                    ViewBag.AllergenLabel = allergenInfo.AllergenLabel;
                    ViewBag.LabelVerified = quality.AllergenLabelingVerified;
                }

                return View(quality);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading quality details: {ex.Message}");
                TempData["Error"] = "Error loading quality details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> RecordXRayTest(int batchId)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(batchId, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.BatchNumber = batch.BatchNumber;
                ViewBag.ProductName = batch.ProductName;

                var model = new CreateXRayTestViewModel { BatchId = batchId };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading X-Ray test form: {ex.Message}");
                TempData["Error"] = "Error loading X-Ray test form.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordXRayTest(CreateXRayTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var jwtToken = HttpContext.Session.GetString("jwt_token");
                    var batch = await _productionApiService.GetProductionBatchDetails(model.BatchId, jwtToken);
                    ViewBag.BatchNumber = batch?.BatchNumber;
                    ViewBag.ProductName = batch?.ProductName;
                    return View(model);
                }

                // Validate X-Ray results
                var xrayValidation = _xrayService.ValidateXRayTest(
                    !model.ForeignObjectDetected,
                    !model.MetalDetected,
                    model.ShapeConsistent,
                    DateTime.UtcNow
                );


                if (!xrayValidation.IsValid)
                {
                    TempData["Warning"] = $"X-Ray Test Issue: {xrayValidation.Message}";
                }

                var jwtToken2 = HttpContext.Session.GetString("jwt_token");
                var testRequest = new RecordXRayTestRequest
                {
                    BatchId = model.BatchId,
                    ForeignObjectDetected = model.ForeignObjectDetected,
                    MetalDetected = model.MetalDetected,
                    ShapeConsistent = model.ShapeConsistent,
                    Result = xrayValidation.IsValid ? "Pass" : "Fail",
                    Notes = model.Notes,
                    TechnicianName = User.Identity.Name
                };

                var result = await _qualityApiService.RecordXRayTest(testRequest, jwtToken2);

                if (result)
                {
                    TempData["Success"] = "X-Ray test recorded successfully.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to record X-Ray test.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recording X-Ray test: {ex.Message}");
                TempData["Error"] = "Error recording X-Ray test.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> RecordCCP(int batchId)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(batchId, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.BatchNumber = batch.BatchNumber;
                ViewBag.ProductName = batch.ProductName;
                ViewBag.CCPOptions = GetCCPOptions();

                var model = new CreateCCPViewModel { BatchId = batchId };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading CCP form: {ex.Message}");
                TempData["Error"] = "Error loading CCP form.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordCCP(CreateCCPViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var jwtToken = HttpContext.Session.GetString("jwt_token");
                    var batch = await _productionApiService.GetProductionBatchDetails(model.BatchId, jwtToken);
                    ViewBag.BatchNumber = batch?.BatchNumber;
                    ViewBag.ProductName = batch?.ProductName;
                    ViewBag.CCPOptions = GetCCPOptions();
                    return View(model);
                }

                var jwtToken2 = HttpContext.Session.GetString("jwt_token");

                // If this CCP relates to temperature, perform temperature validation
                if (!string.IsNullOrEmpty(model.CCPName) && model.CCPName.ToLower().Contains("temp"))
                {
                    if (decimal.TryParse(model.MeasuredValue, out var measuredTemp))
                    {
                        var tv = _temperatureService.ValidateTemperature(measuredTemp, TemperatureValidator.TemperatureType.Ambient);
                        if (!tv.IsValid)
                        {
                            TempData["Warning"] = tv.WarningMessage;
                        }
                    }
                }

                var ccpRequest = new RecordCCPRequest
                {
                    BatchId = model.BatchId,
                    CCPName = model.CCPName,
                    CriticalLimit = model.CriticalLimit,
                    MeasuredValue = model.MeasuredValue,
                    IsAcceptable = model.IsAcceptable,
                    CorrectiveAction = model.CorrectiveAction,
                    Notes = model.Notes,
                    RecordedBy = User.Identity.Name
                };

                var result = await _qualityApiService.RecordCCP(ccpRequest, jwtToken2);

                if (result)
                {
                    TempData["Success"] = "CCP record saved successfully.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to record CCP.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recording CCP: {ex.Message}");
                TempData["Error"] = "Error recording CCP.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> RecordSensoryTest(int batchId)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(batchId, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.BatchNumber = batch.BatchNumber;
                ViewBag.ProductName = batch.ProductName;

                var model = new CreateSensoryTestViewModel { BatchId = batchId };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading sensory test form: {ex.Message}");
                TempData["Error"] = "Error loading sensory test form.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordSensoryTest(CreateSensoryTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var jwtToken = HttpContext.Session.GetString("jwt_token");
                    var batch = await _productionApiService.GetProductionBatchDetails(model.BatchId, jwtToken);
                    ViewBag.BatchNumber = batch?.BatchNumber;
                    ViewBag.ProductName = batch?.ProductName;
                    return View(model);
                }

                var jwtToken2 = HttpContext.Session.GetString("jwt_token");
                var sensoryRequest = new RecordSensoryTestRequest
                {
                    BatchId = model.BatchId,
                    AppearanceRating = model.AppearanceRating,
                    OdorRating = model.OdorRating,
                    TextureRating = model.TextureRating,
                    TasteRating = model.TasteRating,
                    TesterName = model.TesterName ?? User.Identity.Name,
                    Notes = model.Notes
                };

                var result = await _qualityApiService.RecordSensoryTest(sensoryRequest, jwtToken2);

                if (result)
                {
                    TempData["Success"] = "Sensory test recorded successfully.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to record sensory test.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recording sensory test: {ex.Message}");
                TempData["Error"] = "Error recording sensory test.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveQuality(int id, ApproveQualityViewModel model)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var approveRequest = new ApproveQualityRequest
                {
                    QualityId = id,
                    OverallResult = model.OverallResult,
                    ApprovedBy = User.Identity.Name,
                    Comments = model.Comments,
                    HoldReason = model.HoldReason
                };

                var result = await _qualityApiService.ApproveQuality(approveRequest, jwtToken);

                if (result)
                {
                    TempData["Success"] = $"Quality {model.OverallResult.ToLower()} recorded successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to approve quality.";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error approving quality: {ex.Message}");
                TempData["Error"] = "Error approving quality.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> History(int qualityId)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var history = await _qualityApiService.GetQualityHistory(qualityId, jwtToken);

                if (history == null)
                    history = new List<QualityHistoryViewModel>();

                return View(history);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading quality history: {ex.Message}");
                TempData["Error"] = "Error loading quality history.";
                return RedirectToAction(nameof(Details), new { id = qualityId });
            }
        }

        // Helper Methods

        private static List<AllergenType> ParseAllergenStrings(List<string> names)
        {
            var result = new List<AllergenType>();
            foreach (var name in names.Where(n => !string.IsNullOrWhiteSpace(n)))
            {
                if (Enum.TryParse<AllergenType>(name?.Trim().Replace(" ", ""), true, out var allergen))
                    result.Add(allergen);
            }
            return result;
        }

        private List<string> GetCCPOptions()
        {
            return new List<string>
            {
                "Temperature Control",
                "pH Level",
                "Moisture Content",
                "Cooking Time",
                "Cooling Rate",
                "Pasteurization",
                "Sterilization",
                "Allergen Segregation",
                "Pressure Control",
                "Time Control"
            };
        }
    }

    // Request DTOs
    public class RecordXRayTestRequest
    {
        public int BatchId { get; set; }
        public bool ForeignObjectDetected { get; set; }
        public bool MetalDetected { get; set; }
        public bool ShapeConsistent { get; set; }
        public string Result { get; set; }
        public string Notes { get; set; }
        public string TechnicianName { get; set; }
    }

    public class RecordCCPRequest
    {
        public int BatchId { get; set; }
        public string CCPName { get; set; }
        public string CriticalLimit { get; set; }
        public string MeasuredValue { get; set; }
        public bool IsAcceptable { get; set; }
        public string CorrectiveAction { get; set; }
        public string Notes { get; set; }
        public string RecordedBy { get; set; }
    }

    public class RecordSensoryTestRequest
    {
        public int BatchId { get; set; }
        public string AppearanceRating { get; set; }
        public string OdorRating { get; set; }
        public string TextureRating { get; set; }
        public string TasteRating { get; set; }
        public string TesterName { get; set; }
        public string Notes { get; set; }
    }

    public class ApproveQualityRequest
    {
        public int QualityId { get; set; }
        public string OverallResult { get; set; }
        public string ApprovedBy { get; set; }
        public string Comments { get; set; }
        public string HoldReason { get; set; }
    }
}
