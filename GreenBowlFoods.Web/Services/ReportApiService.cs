using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Services
{
    public class ReportApiService : IReportApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReportApiService> _logger;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ReportApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ReportApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private string BuildQuery(string basePath, DateTime? startDate, DateTime? endDate)
        {
            var q = new List<string>();
            if (startDate.HasValue) q.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue) q.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            return q.Count > 0 ? basePath + "?" + string.Join("&", q) : basePath;
        }

        public async Task<SalesReportResponse?> GetSalesReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var url = BuildQuery($"{apiUrl}/report/sales", startDate, endDate);
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<SalesReportResponse>(content, JsonOptions);
                }

                _logger.LogError($"Get sales report failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales report");
                return null;
            }
        }

        public async Task<ProductionReportResponse?> GetProductionReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var url = BuildQuery($"{apiUrl}/report/production", startDate, endDate);
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<ProductionReportResponse>(content, JsonOptions);
                }

                _logger.LogError($"Get production report failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching production report");
                return null;
            }
        }

        public async Task<ShipmentReportResponse?> GetShipmentReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var url = BuildQuery($"{apiUrl}/report/shipment", startDate, endDate);
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<ShipmentReportResponse>(content, JsonOptions);
                }

                _logger.LogError($"Get shipment report failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching shipment report");
                return null;
            }
        }
    }
}
