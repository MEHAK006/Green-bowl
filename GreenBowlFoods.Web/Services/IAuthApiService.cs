using GreenBowlFoods.Web.Models.ApiDtos;

namespace GreenBowlFoods.Web.Services
{
    public interface IAuthApiService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    }

    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthApiService> _logger;

        public AuthApiService(HttpClient httpClient, IConfiguration configuration, ILogger<AuthApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/auth/login", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<LoginResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Login failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                throw;
            }
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{apiUrl}/auth/register", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync<RegisterResponse>();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Registration failed: {response.StatusCode} - {errorContent}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                throw;
            }
        }
    }
}
