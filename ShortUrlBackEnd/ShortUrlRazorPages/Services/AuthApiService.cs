using ShortUrl.RazorPages.Models;
using System.Text;
using System.Text.Json;

namespace ShortUrl.RazorPages.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _http;
        private readonly ILogger<AuthApiService> _logger;

        public AuthApiService(HttpClient http, ILogger<AuthApiService> logger)
        {
            _http = http;
            _logger = logger;
            _http.BaseAddress = new Uri("http://localhost:5044"); // API URL
        }

        public async Task<LoginResponse> LoginAsync(LoginViewModel model)
        {
            try
            {
                var requestData = new
                {
                    userName = model.UserName,
                    password = model.Password
                };

                _logger.LogInformation($"Отправка запроса на логин: {JsonSerializer.Serialize(requestData)}");

                var response = await _http.PostAsJsonAsync("/api/auth/login", requestData);

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Ответ от API (Status: {response.StatusCode}): {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API вернул ошибку: {response.StatusCode}. Содержимое: {responseContent}");
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                if (result == null)
                {
                    throw new Exception("API вернул пустой ответ");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при логине: {ex.Message}");
                throw;
            }
        }

        public async Task RegisterAsync(RegisterViewModel model)
        {
            try
            {
                var requestData = new
                {
                    userName = model.UserName,
                    password = model.Password
                };

                _logger.LogInformation($"Отправка запроса на регистрацию: {JsonSerializer.Serialize(requestData)}");
                _logger.LogInformation($"URL: {_http.BaseAddress}/api/auth/register");

                var response = await _http.PostAsJsonAsync("/api/auth/register", requestData);

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Ответ от API (Status: {response.StatusCode}): {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API вернул ошибку: {response.StatusCode}. Содержимое: {responseContent}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при регистрации: {ex.Message}");
                throw;
            }
        }
    }
}