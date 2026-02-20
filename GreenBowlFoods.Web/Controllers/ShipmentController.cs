using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenBowlFoods.Web.Services;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class ShipmentController : Controller
    {
        private readonly ILogger<ShipmentController> _logger;
        private readonly IShipmentApiService _shipmentApiService;

        public ShipmentController(ILogger<ShipmentController> logger, IShipmentApiService shipmentApiService)
        {
            _logger = logger;
            _shipmentApiService = shipmentApiService;
        }

        private string GetToken()
        {
            return HttpContext.Session.GetString("jwt_token") ?? string.Empty;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Inbound()
        {
            try
            {
                var token = GetToken();
                var shipments = await _shipmentApiService.GetInboundShipmentsAsync(token);
                return View(shipments ?? new List<InboundShipmentDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching inbound shipments");
                return View(new List<InboundShipmentDto>());
            }
        }

        public async Task<IActionResult> Outbound()
        {
            try
            {
                var token = GetToken();
                var shipments = await _shipmentApiService.GetOutboundShipmentsAsync(token);
                return View(shipments ?? new List<OutboundShipmentDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching outbound shipments");
                return View(new List<OutboundShipmentDto>());
            }
        }
    }
}
