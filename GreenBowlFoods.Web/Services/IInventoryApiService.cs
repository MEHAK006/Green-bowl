using System.Net.Http.Headers;
using GreenBowlFoods.Web.Models.ApiDtos;
using GreenBowlFoods.Web.Models.Inventory;

namespace GreenBowlFoods.Web.Services
{
    public interface IInventoryApiService
    {
        Task<ApiResponse> ReceiveInventoryAsync(ReceiveInventoryRequest request, string token);
        Task<ApiResponse> CreateRawMaterialAsync(CreateRawMaterialRequest request, string token);
        Task<List<LowStockItemResponse>> GetLowStockItemsAsync(string token);
        Task<List<ExpiringItemResponse>> GetExpiringItemsAsync(int days, string token);
        Task<AvailableQuantityResponse> GetAvailableQuantityAsync(int materialId, string token);
        Task<ApiResponse> PutInventoryOnQCHoldAsync(int inventoryId, QCHoldRequest request, string token);
        Task<ApiResponse> ReleaseFromQCHoldAsync(int inventoryId, QCReleaseRequest request, string token);
        Task<MaterialDetailViewModel> GetMaterialAsync(int id, string token);
        Task<bool> UpdateMaterialAsync(int id, GreenBowlFoods.Web.Models.ApiDtos.UpdateMaterialRequest request, string token);
        Task<bool> DeleteMaterialAsync(int id, string token);
        Task<List<MaterialViewModel>> GetAvailableMaterials(string token);
        Task<List<MaterialViewModel>> GetMaterialsAsync(string token);

    }

    public class InventoryApiService : IInventoryApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InventoryApiService> _logger;

        public InventoryApiService(HttpClient httpClient, IConfiguration configuration, ILogger<InventoryApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        private string BuildRequestUri(string path)
        {
            var apiBase = _configuration["ApiSettings:BaseUrl"];
            if (_httpClient.BaseAddress != null)
            {
                return path.TrimStart('/');
            }
            if (string.IsNullOrEmpty(apiBase)) return path;
            return $"{apiBase.TrimEnd('/')}/{path.TrimStart('/')}";
        }
        public async Task<MaterialDetailViewModel?> GetMaterialAsync(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(BuildRequestUri($"inventory/materials/{id}"));

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<MaterialDetailViewModel>();
            }
            return null;
        }

        public async Task<bool> UpdateMaterialAsync(int id, GreenBowlFoods.Web.Models.ApiDtos.UpdateMaterialRequest request, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PutAsJsonAsync(BuildRequestUri($"inventory/materials/{id}"), request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteMaterialAsync(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync(BuildRequestUri($"inventory/materials/{id}"));
            return response.IsSuccessStatusCode;
        }

        public async Task<List<MaterialViewModel>> GetAvailableMaterials(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(BuildRequestUri("inventory/materials/available"));

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<List<MaterialViewModel>>() ?? new List<MaterialViewModel>();
            }
            return new List<MaterialViewModel>();
        }

        public async Task<List<MaterialViewModel>> GetMaterialsAsync(string token)
        {
            return await GetAvailableMaterials(token);
        }

        public async Task<ApiResponse> CreateRawMaterialAsync(CreateRawMaterialRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.PostAsJsonAsync(BuildRequestUri("inventory/materials"), request);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var result = System.Text.Json.JsonSerializer.Deserialize<ApiResponse>(jsonContent, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return result ?? new ApiResponse { Message = "Raw material created successfully" };
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Create raw material failed: {response.StatusCode} - {errorContent}");
                return new ApiResponse { Message = errorContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating raw material");
                throw;
            }
        }

        public async Task<ApiResponse> ReceiveInventoryAsync(ReceiveInventoryRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.PostAsJsonAsync(BuildRequestUri("inventory/receive"), request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ApiResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Receive inventory failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving inventory");
                throw;
            }
        }

        public async Task<List<LowStockItemResponse>> GetLowStockItemsAsync(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.GetAsync(BuildRequestUri("inventory/low-stock"));

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<LowStockItemResponse>>();
                }

                _logger.LogError($"Get low stock items failed: {response.StatusCode}");
                return new List<LowStockItemResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching low stock items");
                return new List<LowStockItemResponse>();
            }
        }

        public async Task<List<ExpiringItemResponse>> GetExpiringItemsAsync(int days, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.GetAsync(BuildRequestUri($"inventory/expiring?days={days}"));

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<ExpiringItemResponse>>();
                }

                _logger.LogError($"Get expiring items failed: {response.StatusCode}");
                return new List<ExpiringItemResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching expiring items");
                return new List<ExpiringItemResponse>();
            }
        }

        public async Task<AvailableQuantityResponse> GetAvailableQuantityAsync(int materialId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.GetAsync(BuildRequestUri($"inventory/material/{materialId}/quantity"));

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<AvailableQuantityResponse>();
                }

                _logger.LogError($"Get available quantity failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching available quantity");
                return null;
            }
        }

        public async Task<ApiResponse> PutInventoryOnQCHoldAsync(int inventoryId, QCHoldRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.PostAsJsonAsync(BuildRequestUri($"inventory/{inventoryId}/qc-hold"), request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ApiResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"QC hold failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error putting inventory on QC hold");
                throw;
            }
        }

        public async Task<ApiResponse> ReleaseFromQCHoldAsync(int inventoryId, QCReleaseRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var response = await _httpClient.PostAsJsonAsync(BuildRequestUri($"inventory/{inventoryId}/qc-release"), request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ApiResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"QC release failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing inventory from QC hold");
                throw;
            }
        }
    }
}
