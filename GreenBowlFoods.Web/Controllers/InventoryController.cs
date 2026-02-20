using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenBowlFoods.Web.Services;
using GreenBowlFoods.Web.Models.ApiDtos;
using GreenBowlFoods.Web.Models.Inventory;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly ILogger<InventoryController> _logger;
        private readonly IInventoryApiService _inventoryApiService;

        public InventoryController(ILogger<InventoryController> logger, IInventoryApiService inventoryApiService)
        {
            _logger = logger;
            _inventoryApiService = inventoryApiService;
        }

        private string GetToken()
        {
            return HttpContext.Session.GetString("jwt_token") ?? string.Empty;
        }

        private async Task PopulateReceiveViewBag()
        {
            try
            {
                var materials = await _inventoryApiService.GetMaterialsAsync(GetToken());
                ViewBag.AvailableMaterials = materials?.GroupBy(m => m.MaterialId).Select(g => g.First()).ToList() ?? new List<MaterialViewModel>();
            }
            catch { ViewBag.AvailableMaterials = new List<MaterialViewModel>(); }
            ViewBag.PreselectedMaterialId = (int?)null;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Receive(int? materialId = null)
        {
            try
            {
                var token = GetToken();
                var materials = await _inventoryApiService.GetMaterialsAsync(token);
                ViewBag.AvailableMaterials = materials?.GroupBy(m => m.MaterialId).Select(g => g.First()).ToList() ?? new List<MaterialViewModel>();
                ViewBag.PreselectedMaterialId = materialId;
            }
            catch
            {
                ViewBag.AvailableMaterials = new List<MaterialViewModel>();
                ViewBag.PreselectedMaterialId = materialId;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Receive(ReceiveInventoryRequest request)
        {
            try
            {
                var token = GetToken();
                var result = await _inventoryApiService.ReceiveInventoryAsync(request, token);

                if (result != null)
                {
                    TempData["SuccessMessage"] = "Inventory received successfully!";
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to receive inventory. Please try again.");
                    await PopulateReceiveViewBag();
                    return View();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving inventory");
                ModelState.AddModelError("", "An error occurred while receiving inventory.");
                await PopulateReceiveViewBag();
                return View();
            }
        }

        public async Task<IActionResult> LowStock()
        {
            try
            {
                var token = GetToken();
                var lowStockItems = await _inventoryApiService.GetLowStockItemsAsync(token);
                return View(lowStockItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching low stock items");
                return View(new List<LowStockItemResponse>());
            }
        }

        public async Task<IActionResult> Expiring()
        {
            try
            {
                var token = GetToken();
                const int daysToCheck = 30;
                var expiringItems = await _inventoryApiService.GetExpiringItemsAsync(daysToCheck, token);
                return View(expiringItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching expiring items");
                return View(new List<ExpiringItemResponse>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> PutOnQCHold(int inventoryId, string remarks)
        {
            try
            {
                var token = GetToken();
                var request = new GreenBowlFoods.Web.Models.ApiDtos.QCHoldRequest { Remarks = remarks };
                var result = await _inventoryApiService.PutInventoryOnQCHoldAsync(inventoryId, request, token);

                if (result != null)
                {
                    TempData["SuccessMessage"] = "Inventory put on QC hold successfully!";
                    return RedirectToAction("LowStock");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to put inventory on QC hold.";
                    return RedirectToAction("LowStock");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error putting inventory on QC hold");
                TempData["ErrorMessage"] = "An error occurred while putting inventory on QC hold.";
                return RedirectToAction("LowStock");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReleaseFromQCHold(int inventoryId, bool approved)
        {
            try
            {
                var token = GetToken();
                var request = new GreenBowlFoods.Web.Models.ApiDtos.QCReleaseRequest { Approved = approved };
                var result = await _inventoryApiService.ReleaseFromQCHoldAsync(inventoryId, request, token);

                if (result != null)
                {
                    TempData["SuccessMessage"] = "Inventory released from QC hold successfully!";
                    return RedirectToAction("LowStock");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to release inventory from QC hold.";
                    return RedirectToAction("LowStock");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing inventory from QC hold");
                TempData["ErrorMessage"] = "An error occurred while releasing inventory from QC hold.";
                return RedirectToAction("LowStock");
            }
        }
    }
}
