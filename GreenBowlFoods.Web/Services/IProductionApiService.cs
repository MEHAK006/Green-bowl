using GreenBowlFoods.Web.Models.ApiDtos;
using GreenBowlFoods.Web.Models;
using GreenBowlFoods.Web.Controllers;

namespace GreenBowlFoods.Web.Services
{
    public interface IProductionApiService
    {
        Task<ProductionLotResponse> CreateProductionLotAsync(CreateProductionLotRequest request, string token);
        Task<ProductionBatchResponse> CreateProductionBatchAsync(CreateProductionBatchApiRequest request, string token);
        // Backwards-compatible wrapper used by controllers
        Task<bool> CreateProductionBatch(CreateProductionBatchApiRequest request, string token);
        Task<RecordUsageResponse> RecordBatchUsageAsync(int batchId, string token);
        Task<ApiResponse> CloseBatchAsync(int batchId, CloseBatchRequest request, string token);
        Task<BatchYieldResponse> GetBatchYieldAsync(int batchId, string token);
        // Controller-facing helpers
        Task<List<ProductionViewModel>> GetProductionBatches(string token, int page = 1, string search = "", string status = "", string shift = "");
        Task<ProductionBatchDetailViewModel> GetProductionBatchDetails(int batchId, string token);
        Task<bool> StartProduction(StartProductionRequest request, string token);
        Task<bool> CloseProductionBatch(CloseProductionBatchRequest request, string token);
        Task<bool> RecordTemperatureLog(TemperatureLogViewModel log, string token);
        Task<bool> PlaceQualityHold(PlaceQualityHoldRequest request, string token);
        Task<bool> ReleaseQualityHold(ReleaseQualityHoldRequest request, string token);
        Task<List<ProductionHistoryViewModel>> GetProductionHistory(int batchId, string token);
        Task<List<SelectItemViewModel>> GetProducts(string token);
        Task<List<SelectItemViewModel>> GetEquipment(string token);
        Task<List<SelectItemViewModel>> GetOperators(string token);
        Task<List<SelectItemViewModel>> GetSupervisors(string token);
        Task<List<SelectItemViewModel>> GetAvailableMaterials(string token);
    }

    public class ProductionApiService : IProductionApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ProductionApiService> _logger;

        public ProductionApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ProductionApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<ProductionLotResponse> CreateProductionLotAsync(CreateProductionLotRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/lot", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ProductionLotResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Create production lot failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating production lot");
                throw;
            }
        }

        public async Task<ProductionBatchResponse> CreateProductionBatchAsync(CreateProductionBatchApiRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ProductionBatchResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Create production batch failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating production batch");
                throw;
            }
        }

        // Backwards-compatible wrapper
        public async Task<bool> CreateProductionBatch(CreateProductionBatchApiRequest request, string token)
        {
            var resp = await CreateProductionBatchAsync(request, token);
            return resp != null;
        }

        public async Task<RecordUsageResponse> RecordBatchUsageAsync(int batchId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsync($"{apiUrl}/production/batch/{batchId}/record-usage", null);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<RecordUsageResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Record batch usage failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording batch usage");
                throw;
            }
        }

        public async Task<ApiResponse> CloseBatchAsync(int batchId, CloseBatchRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch/{batchId}/close", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ApiResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Close batch failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing batch");
                throw;
            }
        }

        public async Task<BatchYieldResponse> GetBatchYieldAsync(int batchId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/batch/{batchId}/yield");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<BatchYieldResponse>();
                }

                _logger.LogError($"Get batch yield failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching batch yield");
                return null;
            }
        }

        // Controller-facing implementations
        public async Task<List<ProductionViewModel>> GetProductionBatches(string token, int page = 1, string search = "", string status = "", string shift = "")
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var url = $"{apiUrl}/production/batches?page={page}&search={System.Net.WebUtility.UrlEncode(search)}&status={System.Net.WebUtility.UrlEncode(status)}&shift={System.Net.WebUtility.UrlEncode(shift)}";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<ProductionViewModel>>();
                }

                _logger.LogError($"GetProductionBatches failed: {response.StatusCode}");
                return new List<ProductionViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching production batches");
                return new List<ProductionViewModel>();
            }
        }

        public async Task<ProductionBatchDetailViewModel> GetProductionBatchDetails(int batchId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/batch/{batchId}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ProductionBatchDetailViewModel>();
                }

                _logger.LogError($"GetProductionBatchDetails failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching production batch details");
                return null;
            }
        }

        public async Task<bool> StartProduction(StartProductionRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/start", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting production");
                return false;
            }
        }

        public async Task<bool> CloseProductionBatch(CloseProductionBatchRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch/{request.BatchId}/close", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing production batch");
                return false;
            }
        }

        public async Task<bool> RecordTemperatureLog(TemperatureLogViewModel log, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch/{log.BatchId}/temperature", log);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording temperature log");
                return false;
            }
        }

        public async Task<bool> PlaceQualityHold(PlaceQualityHoldRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch/{request.BatchId}/hold", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing quality hold");
                return false;
            }
        }

        public async Task<bool> ReleaseQualityHold(ReleaseQualityHoldRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/production/batch/{request.BatchId}/release", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing quality hold");
                return false;
            }
        }

        public async Task<List<ProductionHistoryViewModel>> GetProductionHistory(int batchId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/batch/{batchId}/history");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<ProductionHistoryViewModel>>();
                }

                _logger.LogError($"GetProductionHistory failed: {response.StatusCode}");
                return new List<ProductionHistoryViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching production history");
                return new List<ProductionHistoryViewModel>();
            }
        }

        public async Task<List<SelectItemViewModel>> GetProducts(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/products");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsAsync<List<SelectItemViewModel>>();
                return new List<SelectItemViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products");
                return new List<SelectItemViewModel>();
            }
        }

        public async Task<List<SelectItemViewModel>> GetEquipment(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/equipment");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsAsync<List<SelectItemViewModel>>();
                return new List<SelectItemViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching equipment");
                return new List<SelectItemViewModel>();
            }
        }

        public async Task<List<SelectItemViewModel>> GetOperators(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/operators");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsAsync<List<SelectItemViewModel>>();
                return new List<SelectItemViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching operators");
                return new List<SelectItemViewModel>();
            }
        }

        public async Task<List<SelectItemViewModel>> GetSupervisors(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/production/supervisors");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsAsync<List<SelectItemViewModel>>();
                return new List<SelectItemViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching supervisors");
                return new List<SelectItemViewModel>();
            }
        }

        public async Task<List<SelectItemViewModel>> GetAvailableMaterials(string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/inventory/available-materials");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsAsync<List<SelectItemViewModel>>();
                return new List<SelectItemViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching available materials");
                return new List<SelectItemViewModel>();
            }
        }
    }
}
