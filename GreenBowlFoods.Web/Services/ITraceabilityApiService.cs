using GreenBowlFoods.Web.Models.ApiDtos;

namespace GreenBowlFoods.Web.Services
{
    public interface ITraceabilityApiService
    {
        Task<ForwardTraceResponse> GetForwardTraceAsync(string lotNumber, string token);
        Task<BackwardTraceResponse> GetBackwardTraceAsync(string lotNumber, string token);
    }

    public class TraceabilityApiService : ITraceabilityApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TraceabilityApiService> _logger;

        public TraceabilityApiService(HttpClient httpClient, IConfiguration configuration, ILogger<TraceabilityApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private void SetAuthorizationHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<ForwardTraceResponse> GetForwardTraceAsync(string lotNumber, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/traceability/forward/{lotNumber}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<ForwardTraceResponse>();
                }

                _logger.LogError($"Get forward trace failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching forward trace");
                return null;
            }
        }

        public async Task<BackwardTraceResponse> GetBackwardTraceAsync(string lotNumber, string token)
        {
            try
            {
                SetAuthorizationHeader(token);
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.GetAsync($"{apiUrl}/traceability/backward/{lotNumber}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<BackwardTraceResponse>();
                }

                _logger.LogError($"Get backward trace failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching backward trace");
                return null;
            }
        }
    }
}
