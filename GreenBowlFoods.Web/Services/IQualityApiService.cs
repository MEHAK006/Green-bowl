using GreenBowlFoods.Web.Models.ApiDtos;
using GreenBowlFoods.Web.Models;
using GreenBowlFoods.Web.Controllers;

namespace GreenBowlFoods.Web.Services
{
    public interface IQualityApiService
    {
        Task<XRayCheckResponse> AddXRayCheckAsync(AddXRayCheckRequest request, string token);
        Task<CCPRecordResponse> AddCCPRecordAsync(AddCCPRecordRequest request, string token);
        Task<QualityTestResponse> AddQualityTestAsync(AddQualityTestRequest request, string token);
        Task<QualityHoldResponse> TriggerQualityHoldAsync(int batchId, QualityHoldRequest request, string token);
        Task<QualityReleaseResponse> ReleaseQualityHoldAsync(int batchId, QualityReleaseRequest request, string token);
        // Controller-facing helpers
        Task<List<QualityViewModel>> GetQualityTests(string token, int page = 1, string search = "", string status = "");
        Task<QualityDetailViewModel> GetQualityDetails(int id, string token);
        Task<bool> RecordXRayTest(RecordXRayTestRequest request, string token);
        Task<bool> RecordCCP(RecordCCPRequest request, string token);
        Task<bool> RecordSensoryTest(RecordSensoryTestRequest request, string token);
        Task<bool> ApproveQuality(ApproveQualityRequest request, string token);
        Task<List<QualityHistoryViewModel>> GetQualityHistory(int qualityId, string token);
    }

    public class QualityApiService : IQualityApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<QualityApiService> _logger;

        public QualityApiService(HttpClient httpClient, IConfiguration configuration, ILogger<QualityApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<XRayCheckResponse> AddXRayCheckAsync(AddXRayCheckRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/xray", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<XRayCheckResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Add X-Ray check failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding X-Ray check");
                throw;
            }
        }

        public async Task<CCPRecordResponse> AddCCPRecordAsync(AddCCPRecordRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/ccp", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<CCPRecordResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Add CCP record failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding CCP record");
                throw;
            }
        }

        public async Task<QualityTestResponse> AddQualityTestAsync(AddQualityTestRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/test", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<QualityTestResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Add quality test failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding quality test");
                throw;
            }
        }

        public async Task<QualityHoldResponse> TriggerQualityHoldAsync(int batchId, QualityHoldRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/batch/{batchId}/hold", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<QualityHoldResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Trigger quality hold failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error triggering quality hold");
                throw;
            }
        }

        public async Task<QualityReleaseResponse> ReleaseQualityHoldAsync(int batchId, QualityReleaseRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/batch/{batchId}/release", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<QualityReleaseResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Release quality hold failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing quality hold");
                throw;
            }
        }

        // Controller-facing implementations
        public async Task<List<QualityViewModel>> GetQualityTests(string token, int page = 1, string search = "", string status = "")
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var url = $"{apiUrl}/quality/tests?page={page}&search={System.Net.WebUtility.UrlEncode(search)}&status={System.Net.WebUtility.UrlEncode(status)}";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<QualityViewModel>>();
                }

                _logger.LogError($"GetQualityTests failed: {response.StatusCode}");
                return new List<QualityViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching quality tests");
                return new List<QualityViewModel>();
            }
        }

        public async Task<QualityDetailViewModel> GetQualityDetails(int id, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/quality/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<QualityDetailViewModel>();
                }

                _logger.LogError($"GetQualityDetails failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching quality details");
                return null;
            }
        }

        public async Task<bool> RecordXRayTest(RecordXRayTestRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/xray", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording xray test");
                return false;
            }
        }

        public async Task<bool> RecordCCP(RecordCCPRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/ccp", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording CCP");
                return false;
            }
        }

        public async Task<bool> RecordSensoryTest(RecordSensoryTestRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/test", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording sensory test");
                return false;
            }
        }

        public async Task<bool> ApproveQuality(ApproveQualityRequest request, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/quality/{request.QualityId}/approve", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving quality");
                return false;
            }
        }

        public async Task<List<QualityHistoryViewModel>> GetQualityHistory(int qualityId, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/quality/{qualityId}/history");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<List<QualityHistoryViewModel>>();
                }

                _logger.LogError($"GetQualityHistory failed: {response.StatusCode}");
                return new List<QualityHistoryViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching quality history");
                return new List<QualityHistoryViewModel>();
            }
        }
    }
}
