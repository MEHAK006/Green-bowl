using System.Net.Http.Headers;
using GreenBowlFoods.Web.Services;

namespace GreenBowlFoods.Web.Services
{
    public class InvoiceApiService : IInvoiceApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InvoiceApiService> _logger;

        public InvoiceApiService(HttpClient httpClient, IConfiguration configuration, ILogger<InvoiceApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<InvoiceDto>> GetAllInvoicesAsync(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/invoice");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<InvoiceDto>>() ?? new List<InvoiceDto>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Get invoices failed: {response.StatusCode} - {errorContent}");
                return new List<InvoiceDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices");
                throw;
            }
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(int id, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/invoice/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<InvoiceDto>();
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogInformation($"Invoice {id} not found");
                    return null;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Get invoice failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice");
                throw;
            }
        }

        public async Task<ApiResponse> CreateInvoiceAsync(CreateInvoiceRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/invoice", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<dynamic>();
                    return new ApiResponse
                    {
                        Message = (string)result?.message ?? "Invoice created successfully",
                        InvoiceId = (int?)result?.invoiceId,
                        InvoiceNumber = (string)result?.invoiceNumber
                    };
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Create invoice failed: {response.StatusCode} - {errorContent}");
                return new ApiResponse { Message = errorContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                return new ApiResponse { Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ApiResponse> UpdateInvoiceAsync(int id, UpdateInvoiceRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PutAsJsonAsync($"{apiUrl}/invoice/{id}", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<dynamic>();
                    return new ApiResponse
                    {
                        Message = (string)result?.message ?? "Invoice updated successfully"
                    };
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Update invoice failed: {response.StatusCode} - {errorContent}");
                return new ApiResponse { Message = errorContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating invoice");
                return new ApiResponse { Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ApiResponse> DeleteInvoiceAsync(int id, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.DeleteAsync($"{apiUrl}/invoice/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<dynamic>();
                    return new ApiResponse
                    {
                        Message = (string)result?.message ?? "Invoice deleted successfully"
                    };
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Delete invoice failed: {response.StatusCode} - {errorContent}");
                return new ApiResponse { Message = errorContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting invoice");
                return new ApiResponse { Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<List<InvoiceDto>> GetInvoicesByOrderAsync(int orderId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/invoice/by-order/{orderId}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<InvoiceDto>>() ?? new List<InvoiceDto>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Get invoices by order failed: {response.StatusCode} - {errorContent}");
                return new List<InvoiceDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices by order");
                throw;
            }
        }
    }
}
