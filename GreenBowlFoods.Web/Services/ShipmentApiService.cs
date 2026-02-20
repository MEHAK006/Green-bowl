using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Services
{
    public class ShipmentApiService : IShipmentApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ShipmentApiService> _logger;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ShipmentApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ShipmentApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<OutboundShipmentDto>> GetOutboundShipmentsAsync(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/shipment/outbound");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<OutboundShipmentDto>>(content, JsonOptions) ?? new List<OutboundShipmentDto>();
                }

                _logger.LogError($"Get outbound shipments failed: {response.StatusCode}");
                return new List<OutboundShipmentDto>();
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching outbound shipments");
                return new List<OutboundShipmentDto>();
            }
        }

        public async Task<OutboundShipmentDetailDto?> GetOutboundShipmentByIdAsync(int id, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/shipment/outbound/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<OutboundShipmentDetailDto>(content, JsonOptions);
                }

                return null;
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching shipment details");
                return null;
            }
        }

        public async Task<List<InboundShipmentDto>> GetInboundShipmentsAsync(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/shipment/inbound");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<InboundShipmentDto>>(content, JsonOptions) ?? new List<InboundShipmentDto>();
                }

                _logger.LogError($"Get inbound shipments failed: {response.StatusCode}");
                return new List<InboundShipmentDto>();
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching inbound shipments");
                return new List<InboundShipmentDto>();
            }
        }

        public async Task<InboundShipmentDetailDto?> GetInboundShipmentByIdAsync(int id, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/shipment/inbound/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<InboundShipmentDetailDto>(content, JsonOptions);
                }

                return null;
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching inbound shipment details");
                return null;
            }
        }
    }
}
