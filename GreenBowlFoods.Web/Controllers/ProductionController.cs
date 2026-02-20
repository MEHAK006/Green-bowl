using GreenBowlFoods.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class ProductionController : Controller
    {
        private readonly IProductionApiService _productionApiService;
        private readonly IInventoryApiService _inventoryApiService;
        private readonly ITemperatureValidationService _temperatureService;
        private readonly IEquipmentInspectionValidationService _equipmentInspectionService;
        private readonly ILotNumberGenerationService _lotNumberService;
        private readonly IAllergenTrackingService _allergenService;
        private readonly ILogger<ProductionController> _logger;

        public ProductionController(
            IProductionApiService productionApiService,
            IInventoryApiService inventoryApiService,
            ITemperatureValidationService temperatureService,
            IEquipmentInspectionValidationService equipmentInspectionService,
            ILotNumberGenerationService lotNumberService,
            IAllergenTrackingService allergenService,
            ILogger<ProductionController> logger)
        {
            _productionApiService = productionApiService;
            _inventoryApiService = inventoryApiService;
            _temperatureService = temperatureService;
            _equipmentInspectionService = equipmentInspectionService;
            _lotNumberService = lotNumberService;
            _allergenService = allergenService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string search = "", string status = "", string shift = "")
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batches = await _productionApiService.GetProductionBatches(jwtToken, page, search, status, shift);

                if (batches == null)
                    batches = new List<ProductionViewModel>();

                var listViewModel = new ProductionListViewModel
                {
                    PageNumber = page,
                    PageSize = 20,
                    TotalCount = batches.Count,
                    Batches = batches.ToList(),
                    TodayCount = batches.Count(x => x.ScheduledStart.Date == DateTime.Today),
                    InProgressCount = batches.Count(x => x.Status == "In Progress"),
                    PendingQualityCount = batches.Count(x => x.IsOnQualityHold),
                    TotalPlannedQuantity = batches.Sum(x => x.PlannedQuantity),
                    TotalProducedQuantity = batches.Sum(x => x.ProducedQuantity),
                    AverageYield = batches.Any() ? batches.Average(x => x.YieldPercentage) : 0,
                    SearchTerm = search ?? string.Empty,
                    SelectedStatus = status ?? string.Empty,
                    SelectedShift = shift ?? string.Empty
                };

                return View(listViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading production batches: {ex.Message}");
                TempData["Error"] = "Error loading production batches.";
                return View(new ProductionListViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = new CreateBatchViewModel
                {
                    ScheduledStart = DateTime.Now.AddHours(1),
                    ScheduledEnd = DateTime.Now.AddHours(9),
                    Shift = "A",
                    ProductionLine = "Line 1",
                    Priority = "Normal"
                };

                ViewBag.Products = await GetProducts();
                ViewBag.Equipment = await GetEquipment();
                ViewBag.Operators = await GetOperators();
                ViewBag.Supervisors = await GetSupervisors();
                ViewBag.RawMaterials = await GetAvailableRawMaterials();
                ViewBag.Shifts = GetShifts();
                ViewBag.ProductionLines = GetProductionLines();

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading create batch form: {ex.Message}");
                TempData["Error"] = "Error loading create form.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBatchViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Products = await GetProducts();
                    ViewBag.Equipment = await GetEquipment();
                    ViewBag.Operators = await GetOperators();
                    ViewBag.Supervisors = await GetSupervisors();
                    ViewBag.RawMaterials = await GetAvailableRawMaterials();
                    ViewBag.Shifts = GetShifts();
                    ViewBag.ProductionLines = GetProductionLines();
                    return View(model);
                }

                // Equipment Inspection Validation
                var equipmentInspection = _equipmentInspectionService.ValidateEquipmentStatus(
                    model.EquipmentId.ToString(),
                    model.ProductionLine);

                if (!equipmentInspection.IsInspected)
                {
                    ModelState.AddModelError("EquipmentId", 
                        "Equipment requires inspection before production. Please schedule inspection first.");
                    TempData["Warning"] = "Equipment requires inspection before production.";
                    ViewBag.Products = await GetProducts();
                    ViewBag.Equipment = await GetEquipment();
                    ViewBag.Operators = await GetOperators();
                    ViewBag.Supervisors = await GetSupervisors();
                    ViewBag.RawMaterials = await GetAvailableRawMaterials();
                    ViewBag.Shifts = GetShifts();
                    ViewBag.ProductionLines = GetProductionLines();
                    return View(model);
                }

                // Generate Lot Number
                var lotResult = _lotNumberService.GenerateLotNumber(
                    model.ScheduledStart.DayOfYear,
                    model.ScheduledStart.Hour % 3 + 1);
                var lotNumber = lotResult.GeneratedLotNumber;

                // Check allergen compatibility
                var allergenWarnings = await CheckAllergenCompatibility(model.Ingredients);

                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var createRequest = new GreenBowlFoods.Web.Models.ApiDtos.CreateProductionBatchApiRequest
                {
                    LotId = 0,
                    RecipeId = model.ProductId,
                    PlannedQuantity = model.PlannedQuantity,
                    EquipmentId = model.EquipmentId
                };

                var result = await _productionApiService.CreateProductionBatch(createRequest, jwtToken ?? string.Empty);

                if (result)
                {
                    TempData["Success"] = $"Production batch created successfully. Lot Number: {lotNumber}";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to create production batch.";
                ViewBag.Products = await GetProducts();
                ViewBag.Equipment = await GetEquipment();
                ViewBag.Operators = await GetOperators();
                ViewBag.Supervisors = await GetSupervisors();
                ViewBag.RawMaterials = await GetAvailableRawMaterials();
                ViewBag.Shifts = GetShifts();
                ViewBag.ProductionLines = GetProductionLines();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating production batch: {ex.Message}");
                TempData["Error"] = "Error creating production batch.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(id, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Temperature validation display
                if (batch.TemperatureLogs.Count > 0)
                {
                    var lastTemp = batch.TemperatureLogs.LastOrDefault();
                    var tempValidation = _temperatureService.ValidateTemperature(
                        lastTemp.Temperature, 
                        TemperatureValidator.TemperatureType.Ambient);
                    ViewBag.TemperatureStatus = tempValidation.IsValid ? "Valid" : "Out of Range";
                    ViewBag.TemperatureMessage = tempValidation.WarningMessage;
                }

                // Allergen information
                if (batch.Ingredients.Count > 0)
                {
                    var allergenStrings = batch.Ingredients
                        .Where(x => x.AllergenWarning)
                        .SelectMany(x => x.Allergens ?? new List<string>())
                        .Distinct()
                        .ToList();
                    var allergens = ParseAllergenStrings(allergenStrings);

                    if (allergens.Count > 0)
                    {
                        var allergenInfo = _allergenService.ValidateAllergenContent(allergens, batch.LotNumber);
                        ViewBag.AllergenLabel = allergenInfo.AllergenLabel;
                        ViewBag.CautionaryStatements = allergenInfo.CautionaryStatements;
                    }
                }

                // Equipment inspection status
                var equipmentInspection = _equipmentInspectionService.ValidateEquipmentStatus(
                    batch.EquipmentId, 
                    batch.ProductionLine);
                ViewBag.EquipmentInspectionStatus = equipmentInspection.IsInspected ? "Passed" : "Requires Inspection";
                ViewBag.LastInspectionDate = equipmentInspection.LastInspectionTime;

                return View(batch);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading production batch details: {ex.Message}");
                TempData["Error"] = "Error loading production batch details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> StartProduction(int id)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(id, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Validate equipment inspection
                var equipmentInspection = _equipmentInspectionService.ValidateEquipmentStatus(
                    batch.EquipmentId,
                    batch.ProductionLine);

                if (!equipmentInspection.IsInspected)
                {
                    TempData["Error"] = "Equipment requires inspection before production can start.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var startRequest = new StartProductionRequest
                {
                    BatchId = id,
                    ActualStart = DateTime.Now,
                    OperatorId = batch.OperatorName
                };

                var result = await _productionApiService.StartProduction(startRequest, jwtToken);

                if (result)
                {
                    TempData["Success"] = "Production batch started successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to start production batch.";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error starting production: {ex.Message}");
                TempData["Error"] = "Error starting production.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CloseBatch(int id, EditBatchViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction(nameof(Details), new { id });
                }

                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var batch = await _productionApiService.GetProductionBatchDetails(id, jwtToken);

                if (batch == null)
                {
                    TempData["Error"] = "Production batch not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Calculate yield percentage
                decimal yield = model.PlannedQuantity > 0 
                    ? (model.ProducedQuantity / model.PlannedQuantity) * 100 
                    : 0;

                var closeRequest = new CloseProductionBatchRequest
                {
                    BatchId = id,
                    ProducedQuantity = model.ProducedQuantity,
                    WasteQuantity = model.WasteQuantity,
                    ActualEnd = DateTime.Now,
                    YieldPercentage = yield,
                    Notes = model.Notes
                };

                var result = await _productionApiService.CloseProductionBatch(closeRequest, jwtToken);

                if (result)
                {
                    TempData["Success"] = $"Production batch closed. Yield: {yield:N2}%";
                }
                else
                {
                    TempData["Error"] = "Failed to close production batch.";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error closing production batch: {ex.Message}");
                TempData["Error"] = "Error closing production batch.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RecordTemperature(int batchId, decimal temperature)
        {
            try
            {
                var tempValidation = _temperatureService.ValidateTemperature(
                    temperature,
                    TemperatureValidator.TemperatureType.Ambient);

                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var tempLog = new TemperatureLogViewModel
                {
                    BatchId = batchId,
                    LogTime = DateTime.Now,
                    Temperature = temperature,
                    IsWithinRange = tempValidation.IsValid,
                    Status = tempValidation.IsValid ? "Valid" : "Alert",
                    RecordedBy = User.Identity.Name
                };

                var result = await _productionApiService.RecordTemperatureLog(tempLog, jwtToken);

                if (result)
                {
                    TempData["Success"] = tempValidation.IsValid 
                        ? "Temperature recorded successfully." 
                        : "Temperature recorded with warning.";
                }
                else
                {
                    TempData["Error"] = "Failed to record temperature.";
                }

                return RedirectToAction(nameof(Details), new { id = batchId });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recording temperature: {ex.Message}");
                TempData["Error"] = "Error recording temperature.";
                return RedirectToAction(nameof(Details), new { id = batchId });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceQualityHold(int id, string reason)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var holdRequest = new PlaceQualityHoldRequest
                {
                    BatchId = id,
                    Reason = reason,
                    HoldDate = DateTime.Now,
                    HeldBy = User.Identity.Name
                };

                var result = await _productionApiService.PlaceQualityHold(holdRequest, jwtToken);

                if (result)
                {
                    TempData["Success"] = "Quality hold placed successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to place quality hold.";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error placing quality hold: {ex.Message}");
                TempData["Error"] = "Error placing quality hold.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReleaseQualityHold(int id, string reason)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var releaseRequest = new ReleaseQualityHoldRequest
                {
                    BatchId = id,
                    Reason = reason,
                    ReleaseDate = DateTime.Now,
                    ReleasedBy = User.Identity.Name
                };

                var result = await _productionApiService.ReleaseQualityHold(releaseRequest, jwtToken);

                if (result)
                {
                    TempData["Success"] = "Quality hold released successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to release quality hold.";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error releasing quality hold: {ex.Message}");
                TempData["Error"] = "Error releasing quality hold.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> History(int batchId)
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var history = await _productionApiService.GetProductionHistory(batchId, jwtToken);

                if (history == null)
                    history = new List<ProductionHistoryViewModel>();

                return View(history);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading production history: {ex.Message}");
                TempData["Error"] = "Error loading production history.";
                return RedirectToAction(nameof(Details), new { id = batchId });
            }
        }

        // Helper Methods

        private async Task<List<SelectItemViewModel>> GetProducts()
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                return await _productionApiService.GetProducts(jwtToken) ?? new List<SelectItemViewModel>();
            }
            catch
            {
                return new List<SelectItemViewModel>();
            }
        }

        private async Task<List<SelectItemViewModel>> GetEquipment()
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                return await _productionApiService.GetEquipment(jwtToken) ?? new List<SelectItemViewModel>();
            }
            catch
            {
                return new List<SelectItemViewModel>();
            }
        }

        private async Task<List<SelectItemViewModel>> GetOperators()
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                return await _productionApiService.GetOperators(jwtToken) ?? new List<SelectItemViewModel>();
            }
            catch
            {
                return new List<SelectItemViewModel>();
            }
        }

        private async Task<List<SelectItemViewModel>> GetSupervisors()
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                return await _productionApiService.GetSupervisors(jwtToken) ?? new List<SelectItemViewModel>();
            }
            catch
            {
                return new List<SelectItemViewModel>();
            }
        }

        private async Task<List<SelectItemViewModel>> GetAvailableRawMaterials()
        {
            try
            {
                var jwtToken = HttpContext.Session.GetString("jwt_token");
                var materials = await _inventoryApiService.GetAvailableMaterials(jwtToken);
                if (materials == null) return new List<SelectItemViewModel>();
                return materials.Select(m => new SelectItemViewModel { Id = m.MaterialId, Name = m.MaterialName ?? "" }).ToList();
            }
            catch
            {
                return new List<SelectItemViewModel>();
            }
        }

        private List<string> GetShifts() => new List<string> { "A", "B", "C", "Night" };

        private List<string> GetProductionLines() => new List<string> 
        { 
            "Line 1", "Line 2", "Line 3", "Line 4", "Line 5" 
        };

        private async Task<List<string>> CheckAllergenCompatibility(List<BatchIngredientViewModel> ingredients)
        {
            var warnings = new List<string>();
            var allergenList = new List<string>();

            foreach (var ingredient in ingredients)
            {
                if (ingredient.Allergens.Count > 0)
                {
                    allergenList.AddRange(ingredient.Allergens);
                    warnings.Add($"{ingredient.MaterialName} contains allergens");
                }
            }

            if (allergenList.Count > 0)
            {
                var allergenTypes = ParseAllergenStrings(allergenList);
                var validation = _allergenService.ValidateAllergenContent(allergenTypes, "");
                if (!validation.IsCompliant)
                {
                    warnings.Add("Cross-contamination risk detected");
                }
            }

            return warnings;
        }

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
    }

    // Request DTOs
    public class CreateProductionBatchRequest
    {
        public int ProductId { get; set; }
        public decimal PlannedQuantity { get; set; }
        public string Unit { get; set; }
        public DateTime ScheduledStart { get; set; }
        public DateTime ScheduledEnd { get; set; }
        public string LotNumber { get; set; }
        public int EquipmentId { get; set; }
        public string ProductionLine { get; set; }
        public string Shift { get; set; }
        public int OperatorId { get; set; }
        public int? SupervisorId { get; set; }
        public List<BatchIngredientViewModel> Ingredients { get; set; }
        public string Notes { get; set; }
        public string Priority { get; set; }
        public List<string> AllergenWarnings { get; set; }
    }

    public class StartProductionRequest
    {
        public int BatchId { get; set; }
        public DateTime ActualStart { get; set; }
        public string OperatorId { get; set; }
    }

    public class CloseProductionBatchRequest
    {
        public int BatchId { get; set; }
        public decimal ProducedQuantity { get; set; }
        public decimal WasteQuantity { get; set; }
        public DateTime ActualEnd { get; set; }
        public decimal YieldPercentage { get; set; }
        public string Notes { get; set; }
    }

    public class PlaceQualityHoldRequest
    {
        public int BatchId { get; set; }
        public string Reason { get; set; }
        public DateTime HoldDate { get; set; }
        public string HeldBy { get; set; }
    }

    public class ReleaseQualityHoldRequest
    {
        public int BatchId { get; set; }
        public string Reason { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string ReleasedBy { get; set; }
    }

    public class SelectItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
