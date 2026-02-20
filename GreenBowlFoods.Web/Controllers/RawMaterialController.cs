using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GreenBowlFoods.Web.Services;
using GreenBowlFoods.Web.Models;
using GreenBowlFoods.Web.Models.ApiDtos;
using GreenBowlFoods.Web.Models.Inventory;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [Route("RawMaterial")]
    public class RawMaterialController : Controller
    {
        private readonly IInventoryApiService _inventoryService;
        private readonly ITemperatureValidationService _temperatureService;
        private readonly IQCHoldValidationService _qcHoldService;
        private readonly IAllergenTrackingService _allergenService;
        private readonly ILogger<RawMaterialController> _logger;

        public RawMaterialController(
            IInventoryApiService inventoryService,
            ITemperatureValidationService temperatureService,
            IQCHoldValidationService qcHoldService,
            IAllergenTrackingService allergenService,
            ILogger<RawMaterialController> logger)
        {
            _inventoryService = inventoryService;
            _temperatureService = temperatureService;
            _qcHoldService = qcHoldService;
            _allergenService = allergenService;
            _logger = logger;
        }

        private string GetToken() => HttpContext.Session.GetString("jwt_token") ?? string.Empty;

        private string GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";

        // ===== INDEX / LIST =====

        [HttpGet("")]
        public async Task<IActionResult> Index(int page = 1, string search = null, string category = null, string status = null)
        {
            try
            {
                const int pageSize = 20;

                // Get materials from API
                var materials = await _inventoryService.GetMaterialsAsync(GetToken());

                if (materials == null)
                    materials = new List<MaterialViewModel>();

                // Filter by search term
                if (!string.IsNullOrWhiteSpace(search))
                {
                    // Simple filtering (ideally done in API)
                    // materials = materials.Where(m => /* filter logic */).ToList();
                }

                // Get statistics
                var stats = CalculateStatistics(materials.Cast<object>().ToList());

                var viewModel = new RawMaterialListViewModel
                {
                    Materials = materials.Select(m => MapToViewModel((object)m)).ToList(),
                    TotalCount = materials.Count,
                    PageNumber = page,
                    PageSize = pageSize,
                    SearchTerm = search,
                    SelectedCategory = category,
                    SelectedStatus = status,
                    LowStockCount = stats.LowStockCount,
                    ExpiringCount = stats.ExpiringCount,
                    QCHoldCount = stats.QCHoldCount,
                    TotalValue = stats.TotalValue
                };

                ViewBag.AvailableCategories = GetCategories();
                ViewBag.AvailableSuppliers = GetSuppliers();
                ViewBag.AvailableStatuses = GetStatuses();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading raw materials list");
                TempData["ErrorMessage"] = "Failed to load raw materials";
                return RedirectToAction("Index", "Home");
            }
        }

        // ===== DETAILS =====

        [HttpGet("Details/{id}")]
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(string id)
        {
            try
            {
                if (!int.TryParse(id, out var materialId))
                    return NotFound();
                // Get material from API
                var material = await _inventoryService.GetMaterialAsync(materialId, GetToken());

                if (material == null)
                    return NotFound();

                var viewModel = MapToViewModel(material);

                // Validate temperature if set
                if (viewModel.StorageTemperature.HasValue && !string.IsNullOrEmpty(viewModel.TemperatureType))
                {
                    var tempTypeStr = viewModel.TemperatureType?.Replace("Chilled", "Refrigerated") ?? "Ambient";
                    var tempValidation = _temperatureService.ValidateTemperature(
                        viewModel.StorageTemperature.Value,
                        (TemperatureValidator.TemperatureType)Enum.Parse(typeof(TemperatureValidator.TemperatureType), tempTypeStr, true));

                    ViewBag.TemperatureValidation = tempValidation;
                    ViewBag.TemperatureStatus = tempValidation.IsValid ? "✓ Valid" : "❌ Warning";
                }

                // Check QC hold status
                if (viewModel.IsOnQCHold)
                {
                    var holdValidation = _qcHoldService.ValidateMaterialUsage(
                        isOnQCHold: true,
                        holdDate: viewModel.QCHoldDate,
                        holdReason: viewModel.QCHoldReason,
                        expectedReleaseDate: viewModel.ExpectedReleaseDate);

                    ViewBag.QCHoldValidation = holdValidation;
                    ViewBag.QCHoldWarning = _qcHoldService.GetQCHoldWarning(viewModel.QCHoldDate ?? DateTime.Now);
                }

                // Display allergen information
                if (!string.IsNullOrEmpty(viewModel.Allergens))
                {
                    var allergenList = viewModel.Allergens.Split(',').Select(a => (AllergenType)Enum.Parse(typeof(AllergenType), a.Trim())).ToList();
                    var allergenInfo = _allergenService.ValidateAllergenContent(allergenList, viewModel.LotNumber);
                    ViewBag.AllergenLabel = allergenInfo.AllergenLabel;
                    ViewBag.CautionaryStatements = allergenInfo.CautionaryStatements;
                }

                ViewBag.Status = GetMaterialStatus(viewModel);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading material details for {id}");
                return NotFound();
            }
        }

        // ===== CREATE =====

        [HttpGet("create")]
        public IActionResult Create()
        {
            ViewBag.AvailableCategories = GetCategories();
            ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
            ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
            return View();
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateRawMaterialViewModel model)
        {
            try
            {
                // Validate temperature if set
                if (model.StorageTemperature.HasValue && !string.IsNullOrEmpty(model.TemperatureType))
                {
                    var tempValidation = _temperatureService.ValidateTemperature(
                        model.StorageTemperature.Value,
                        (TemperatureValidator.TemperatureType)Enum.Parse(typeof(TemperatureValidator.TemperatureType), model.TemperatureType?.Replace("Chilled", "Refrigerated") ?? "Ambient", true));

                    if (!tempValidation.IsValid)
                    {
                        ModelState.AddModelError("StorageTemperature", tempValidation.WarningMessage);
                    }
                    
                    ViewBag.TemperatureMessage = tempValidation.WarningMessage;
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.AvailableCategories = GetCategories();
                    ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                    ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                    return View(model);
                }

                // Prepare allergen list
                string allergenString = model.SelectedAllergens != null 
                    ? string.Join(",", model.SelectedAllergens) 
                    : string.Empty;

                // Create request for API
                var createRequest = new CreateRawMaterialRequest
                {
                    MaterialName = model.Name,
                    MaterialCode = model.Code,
                    Category = model.Category,
                    Quantity = model.InitialQuantity,
                    Unit = model.Unit,
                    UnitPrice = model.UnitPrice,
                    Supplier = model.Supplier,
                    SupplierCode = model.SupplierCode,
                    ReceivedDate = model.ReceivedDate,
                    ExpiryDate = model.ExpiryDate,
                    ReorderLevel = model.ReorderLevel,
                    StorageLocation = model.StorageLocation,
                    StorageTemperature = model.StorageTemperature,
                    TemperatureType = model.TemperatureType,
                    BatchNumber = model.BatchNumber,
                    LotNumber = model.LotNumber,
                    InvoiceNumber = model.InvoiceNumber,
                    Allergens = allergenString,
                    Notes = model.Notes,
                    ReceivedBy = GetCurrentUserId()
                };

                // Call API to create
                var result = await _inventoryService.CreateRawMaterialAsync(createRequest, GetToken());

                if (string.IsNullOrEmpty(result.Message) || result.Message.Contains("Failed") || result.Message.Contains("failed"))
                {
                    TempData["ErrorMessage"] = result.Message ?? "Failed to create raw material";
                    ViewBag.AvailableCategories = GetCategories();
                    ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                    ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                    return View(model);
                }

                _logger.LogInformation($"Raw material created: {model.Name} - Lot: {model.LotNumber}");
                TempData["SuccessMessage"] = $"Raw material '{model.Name}' received successfully";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating raw material");
                TempData["ErrorMessage"] = "An error occurred while creating the raw material";
                ViewBag.AvailableCategories = GetCategories();
                ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                return View(model);
            }
        }

        // ===== EDIT =====

        [HttpGet("Edit/{id}")]
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                if (!int.TryParse(id, out var materialId))
                    return NotFound();
                var material = await _inventoryService.GetMaterialAsync(materialId, GetToken());
                if (material == null)
                    return NotFound();

                var vm = MapToViewModel(material);
                var viewModel = new EditRawMaterialViewModel
                {
                    Id = id,
                    Name = vm.Name,
                    Code = vm.Code,
                    Category = vm.Category,
                    Quantity = vm.Quantity,
                    Unit = vm.Unit,
                    UnitPrice = vm.UnitPrice,
                    Supplier = vm.Supplier,
                    SupplierCode = vm.SupplierCode,
                    ReceivedDate = vm.ReceivedDate,
                    ExpiryDate = vm.ExpiryDate,
                    ReorderLevel = vm.ReorderLevel,
                    StorageLocation = vm.StorageLocation,
                    TemperatureType = vm.TemperatureType,
                    StorageTemperature = vm.StorageTemperature,
                    IsOnQCHold = vm.IsOnQCHold,
                    QCHoldReason = vm.QCHoldReason,
                    ExpectedReleaseDate = vm.ExpectedReleaseDate,
                    Notes = vm.Notes
                };

                ViewBag.AvailableCategories = GetCategories();
                ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading edit form for material {id}");
                return NotFound();
            }
        }

        [HttpPost("Edit/{id}")]
        [HttpPost("{id}/edit")]
        public async Task<IActionResult> Edit(string id, EditRawMaterialViewModel model)
        {
            try
            {
                model.Id = id;

                // Validate temperature if set
                if (model.StorageTemperature.HasValue && !string.IsNullOrEmpty(model.TemperatureType))
                {
                    var tempTypeStr = model.TemperatureType?.Replace("Chilled", "Refrigerated") ?? "Ambient";
                    var tempValidation = _temperatureService.ValidateTemperature(
                        model.StorageTemperature.Value,
                        (TemperatureValidator.TemperatureType)Enum.Parse(typeof(TemperatureValidator.TemperatureType), tempTypeStr, true));

                    if (!tempValidation.IsValid)
                    {
                        ModelState.AddModelError("StorageTemperature", tempValidation.WarningMessage);
                    }
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.AvailableCategories = GetCategories();
                    ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                    ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                    return View(model);
                }

                if (!int.TryParse(id, out var updateId))
                    return NotFound();

                // Update request
                var updateRequest = new GreenBowlFoods.Web.Models.ApiDtos.UpdateMaterialRequest
                {
                    Name = model.Name,
                    Code = model.Code,
                    Category = model.Category,
                    Quantity = model.Quantity,
                    Unit = model.Unit,
                    UnitPrice = model.UnitPrice,
                    ExpiryDate = model.ExpiryDate,
                    ReorderLevel = model.ReorderLevel,
                    StorageLocation = model.StorageLocation,
                    StorageTemperature = model.StorageTemperature,
                    TemperatureType = model.TemperatureType,
                    Notes = model.Notes,
                    IsOnQCHold = model.IsOnQCHold,
                    QCHoldReason = model.QCHoldReason,
                    ExpectedReleaseDate = model.ExpectedReleaseDate,
                    ModifiedBy = GetCurrentUserId()
                };

                // Call API
                var result = await _inventoryService.UpdateMaterialAsync(updateId, updateRequest, GetToken());

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to update raw material";
                    ViewBag.AvailableCategories = GetCategories();
                    ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                    ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                    return View(model);
                }

                _logger.LogInformation($"Raw material updated: {id}");
                TempData["SuccessMessage"] = "Raw material updated successfully";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating raw material {id}");
                TempData["ErrorMessage"] = "An error occurred while updating the raw material";
                ViewBag.AvailableCategories = GetCategories();
                ViewBag.AvailableTemperatureTypes = GetTemperatureTypes();
                ViewBag.AvailableAllergens = _allergenService.GetCommonAllergenList();
                return View(model);
            }
        }

        // ===== QC HOLD OPERATIONS =====

        [HttpPost("{id}/place-qc-hold")]
        public async Task<IActionResult> PlaceQCHold(string id, string reason, DateTime? expectedRelease)
        {
            try
            {
                var holdValidation = _qcHoldService.PlaceOnQCHold(reason, expectedRelease);

                var holdRequest = new QCHoldRequest
                {
                    MaterialId = id,
                    HoldReason = reason,
                    ExpectedReleaseDate = expectedRelease,
                    PlacedBy = GetCurrentUserId()
                };

                // Call API to place hold
                // await _qualityService.PlaceQCHoldAsync(holdRequest, GetToken());

                TempData["SuccessMessage"] = holdValidation.Message;
                _logger.LogInformation($"QC hold placed on material {id}: {reason}");

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error placing QC hold on material {id}");
                TempData["ErrorMessage"] = "Failed to place QC hold";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost("{id}/release-qc-hold")]
        public async Task<IActionResult> ReleaseQCHold(string id, string reason)
        {
            try
            {
                var releaseValidation = _qcHoldService.ValidateQCHoldRelease(
                    isOnQCHold: true,
                    releaseReason: reason);

                if (!releaseValidation.IsValid)
                {
                    TempData["ErrorMessage"] = releaseValidation.Message;
                    return RedirectToAction(nameof(Details), new { id });
                }

                var releaseRequest = new QCReleaseRequest
                {
                    MaterialId = id,
                    ReleaseReason = reason,
                    ReleasedBy = GetCurrentUserId()
                };

                // Call API to release
                // await _qualityService.ReleaseFromQCHoldAsync(releaseRequest, GetToken());

                TempData["SuccessMessage"] = releaseValidation.Message;
                _logger.LogInformation($"QC hold released on material {id}: {reason}");

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error releasing QC hold on material {id}");
                TempData["ErrorMessage"] = "Failed to release QC hold";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // ===== DELETE =====

        [HttpGet("Delete/{id}")]
        [HttpGet("{id}/delete")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                if (!int.TryParse(id, out var materialId))
                    return NotFound();
                var material = await _inventoryService.GetMaterialAsync(materialId, GetToken());
                if (material == null)
                    return NotFound();

                var viewModel = MapToViewModel(material);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading delete confirmation for {id}");
                return NotFound();
            }
        }

        [HttpPost("DeleteConfirmed/{id}")]
        [HttpPost("{id}/delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                if (!int.TryParse(id, out var materialId))
                    return NotFound();
                var result = await _inventoryService.DeleteMaterialAsync(materialId, GetToken());

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to delete raw material";
                    return RedirectToAction(nameof(Details), new { id });
                }

                _logger.LogInformation($"Raw material deleted: {id}");
                TempData["SuccessMessage"] = "Raw material deleted successfully";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting raw material {id}");
                TempData["ErrorMessage"] = "An error occurred while deleting the raw material";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // ===== HELPER METHODS =====

        private static decimal? GetDecimalOrNull(object value)
        {
            if (value == null) return null;
            try { return Convert.ToDecimal(value); } catch { return null; }
        }

        private static object? GetProp(object obj, params string[] names)
        {
            var t = obj.GetType();
            foreach (var n in names)
            {
                var p = t.GetProperty(n);
                if (p != null) return p.GetValue(obj);
            }
            return null;
        }

        private RawMaterialViewModel MapToViewModel(object material)
        {
            // Map API response to ViewModel - supports both Id/Name/Code and MaterialId/MaterialName/MaterialCode
            var idVal = GetProp(material, "Id", "MaterialId", "InventoryId");
            var idStr = idVal?.ToString() ?? "";
            return new RawMaterialViewModel
            {
                Id = idStr,
                Name = GetProp(material, "Name", "MaterialName") as string ?? "",
                Code = GetProp(material, "Code", "MaterialCode") as string ?? "",
                Category = material.GetType().GetProperty("Category")?.GetValue(material) as string,
                Quantity = Convert.ToDecimal(material.GetType().GetProperty("Quantity")?.GetValue(material) ?? 0),
                Unit = material.GetType().GetProperty("Unit")?.GetValue(material) as string,
                UnitPrice = Convert.ToDecimal(material.GetType().GetProperty("UnitPrice")?.GetValue(material) ?? 0),
                Supplier = material.GetType().GetProperty("Supplier")?.GetValue(material) as string,
                SupplierCode = material.GetType().GetProperty("SupplierCode")?.GetValue(material) as string,
                ReceivedDate = (DateTime)(material.GetType().GetProperty("ReceivedDate")?.GetValue(material) ?? DateTime.Now),
                ExpiryDate = material.GetType().GetProperty("ExpiryDate")?.GetValue(material) as DateTime?,
                ReorderLevel = Convert.ToDecimal(material.GetType().GetProperty("ReorderLevel")?.GetValue(material) ?? 0),
                StorageLocation = material.GetType().GetProperty("StorageLocation")?.GetValue(material) as string,
                TemperatureType = material.GetType().GetProperty("TemperatureType")?.GetValue(material) as string,
                StorageTemperature = GetDecimalOrNull(material.GetType().GetProperty("StorageTemperature")?.GetValue(material)),
                IsOnQCHold = (bool)(material.GetType().GetProperty("IsOnQCHold")?.GetValue(material) ?? false),
                QCHoldReason = material.GetType().GetProperty("QCHoldReason")?.GetValue(material) as string,
                QCHoldDate = material.GetType().GetProperty("QCHoldDate")?.GetValue(material) as DateTime?,
                ExpectedReleaseDate = material.GetType().GetProperty("ExpectedReleaseDate")?.GetValue(material) as DateTime?,
                Allergens = material.GetType().GetProperty("Allergens")?.GetValue(material) as string,
                LotNumber = material.GetType().GetProperty("LotNumber")?.GetValue(material) as string,
                BatchNumber = material.GetType().GetProperty("BatchNumber")?.GetValue(material) as string,
                InvoiceNumber = material.GetType().GetProperty("InvoiceNumber")?.GetValue(material) as string,
                Status = material.GetType().GetProperty("Status")?.GetValue(material) as string,
                Notes = material.GetType().GetProperty("Notes")?.GetValue(material) as string,
                CreatedDate = (DateTime)(material.GetType().GetProperty("CreatedDate")?.GetValue(material) ?? DateTime.Now),
                CreatedBy = material.GetType().GetProperty("CreatedBy")?.GetValue(material) as string,
                LastModifiedDate = material.GetType().GetProperty("LastModifiedDate")?.GetValue(material) as DateTime?,
                LastModifiedBy = material.GetType().GetProperty("LastModifiedBy")?.GetValue(material) as string
            };
        }

        private string GetMaterialStatus(RawMaterialViewModel material)
        {
            if (material.IsOnQCHold)
                return "On QC Hold";

            if (material.ExpiryDate.HasValue && material.DaysToExpiry <= 7)
                return "Expiring Soon";

            if (material.ExpiryDate.HasValue && material.DaysToExpiry <= 0)
                return "Expired";

            if (material.Quantity <= material.ReorderLevel)
                return "Low Stock";

            return "Available";
        }

        private List<string> GetCategories()
        {
            return new List<string>
            {
                "Vegetables",
                "Fruits",
                "Proteins",
                "Grains",
                "Seasonings",
                "Preservatives",
                "Packaging",
                "Supplies"
            };
        }

        private List<string> GetTemperatureTypes()
        {
            return new List<string>
            {
                "Ambient",
                "Refrigerated",
                "Frozen"
            };
        }

        private List<string> GetStatuses()
        {
            return new List<string>
            {
                "Available",
                "Low Stock",
                "Expiring Soon",
                "Expired",
                "On QC Hold"
            };
        }

        private List<string> GetSuppliers()
        {
            // Get from API or database
            return new List<string> { "Supplier 1", "Supplier 2", "Supplier 3" };
        }

        private RawMaterialStatisticsViewModel CalculateStatistics(List<object> materials)
        {
            var stats = new RawMaterialStatisticsViewModel
            {
                TotalMaterials = materials.Count,
                LowStockCount = 0,
                ExpiringCount = 0,
                QCHoldCount = 0,
                TotalValue = 0
            };

            foreach (var m in materials)
            {
                var material = MapToViewModel(m);

                if (material.Quantity <= material.ReorderLevel)
                    stats.LowStockCount++;

                if (material.ExpiryDate.HasValue && material.DaysToExpiry <= 7)
                    stats.ExpiringCount++;

                if (material.IsOnQCHold)
                    stats.QCHoldCount++;

                stats.TotalValue += material.Quantity * material.UnitPrice;
            }

            return stats;
        }
    }

    // DTOs for API Requests (if not already defined)
    public class UpdateMaterialRequest
    {
        public string Id { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal ReorderLevel { get; set; }
        public string StorageLocation { get; set; }
        public decimal? StorageTemperature { get; set; }
        public string TemperatureType { get; set; }
        public string Notes { get; set; }
        public bool IsOnQCHold { get; set; }
        public string QCHoldReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class QCHoldRequest
    {
        public string MaterialId { get; set; }
        public string HoldReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public string PlacedBy { get; set; }
    }

    public class QCReleaseRequest
    {
        public string MaterialId { get; set; }
        public string ReleaseReason { get; set; }
        public string ReleasedBy { get; set; }
    }
}
