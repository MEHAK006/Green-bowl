using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenBowlFoods.Web.Services;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ILogger<ReportController> _logger;
        private readonly ITraceabilityApiService _traceabilityApiService;
        private readonly IReportApiService _reportApiService;

        public ReportController(ILogger<ReportController> logger, ITraceabilityApiService traceabilityApiService, IReportApiService reportApiService)
        {
            _logger = logger;
            _traceabilityApiService = traceabilityApiService;
            _reportApiService = reportApiService;
        }

        private string GetToken()
        {
            return HttpContext.Session.GetString("jwt_token") ?? string.Empty;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Sales(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var token = GetToken();
                var report = await _reportApiService.GetSalesReportAsync(token, startDate, endDate);
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                return View(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales report");
                return View(new SalesReportResponse { Items = new List<SalesReportItem>() });
            }
        }

        public async Task<IActionResult> Production(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var token = GetToken();
                var report = await _reportApiService.GetProductionReportAsync(token, startDate, endDate);
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                return View(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching production report");
                return View(new ProductionReportResponse { Items = new List<ProductionReportItem>() });
            }
        }

        public async Task<IActionResult> Shipment(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var token = GetToken();
                var report = await _reportApiService.GetShipmentReportAsync(token, startDate, endDate);
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                return View(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching shipment report");
                return View(new ShipmentReportResponse { Items = new List<ShipmentReportItem>() });
            }
        }

        public async Task<IActionResult> Traceability(string lotNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(lotNumber))
                {
                    return View();
                }

                var token = GetToken();
                
                // Try to get forward trace first (raw material)
                var forwardTrace = await _traceabilityApiService.GetForwardTraceAsync(lotNumber, token);
                if (forwardTrace != null)
                {
                    ViewBag.LotNumber = lotNumber;
                    ViewBag.TraceType = "Forward";
                    return View(forwardTrace);
                }

                // Try to get backward trace (finished goods)
                var backwardTrace = await _traceabilityApiService.GetBackwardTraceAsync(lotNumber, token);
                if (backwardTrace != null)
                {
                    ViewBag.LotNumber = lotNumber;
                    ViewBag.TraceType = "Backward";
                    return View("TraceabilityBackward", backwardTrace);
                }

                TempData["ErrorMessage"] = "Lot number not found in the system.";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching traceability information");
                TempData["ErrorMessage"] = "An error occurred while fetching traceability information.";
                return View();
            }
        }
    }
}
