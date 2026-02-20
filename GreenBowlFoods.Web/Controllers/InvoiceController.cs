using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenBowlFoods.Web.Services;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly ILogger<InvoiceController> _logger;
        private readonly IInvoiceApiService _invoiceApiService;

        public InvoiceController(ILogger<InvoiceController> logger, IInvoiceApiService invoiceApiService)
        {
            _logger = logger;
            _invoiceApiService = invoiceApiService;
        }

        private string GetToken()
        {
            return HttpContext.Session.GetString("jwt_token") ?? string.Empty;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var token = GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                var invoices = await _invoiceApiService.GetAllInvoicesAsync(token);
                return View(invoices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices");
                TempData["ErrorMessage"] = "Error loading invoices. Please try again.";
                return View(new List<InvoiceDto>());
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var token = GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create invoice page");
                TempData["ErrorMessage"] = "Error loading the form. Please try again.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInvoiceRequest request)
        {
            try
            {
                var token = GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please fill in all required fields.";
                    return View(request);
                }

                var result = await _invoiceApiService.CreateInvoiceAsync(request, token);

                if (string.IsNullOrEmpty(result.Message) || result.Message.Contains("Error") || result.Message.Contains("error"))
                {
                    TempData["ErrorMessage"] = result.Message ?? "Failed to create invoice";
                    return View(request);
                }

                TempData["SuccessMessage"] = $"Invoice {result.InvoiceNumber} created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return View(request);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var token = GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                var invoice = await _invoiceApiService.GetInvoiceByIdAsync(id, token);

                if (invoice == null)
                {
                    TempData["ErrorMessage"] = "Invoice not found.";
                    return RedirectToAction("Index");
                }

                return View(invoice);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice details");
                TempData["ErrorMessage"] = "Error loading invoice details. Please try again.";
                return RedirectToAction("Index");
            }
        }
    }
}
