using System.Text;
using System.Text.Json;

namespace AlinaBitkova.WinForms.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly JsonSerializerOptions _jsonOptions;

        // Пробуем разные возможные порты
        public ApiClient(string baseUrl = null)
        {
            // Автоматическое определение правильного URL
            _baseUrl = baseUrl ?? FindAvailableApiUrl();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };

            Console.WriteLine($"API URL: {_baseUrl}");
        }

        /// <summary>
        /// Поиск доступного API сервера
        /// </summary>
        private string FindAvailableApiUrl()
        {
            var possibleUrls = new[]
            {
                "https://localhost:5001",
                "http://localhost:5000",
                "https://localhost:44300",
                "http://localhost:44300",
                "https://localhost:44301",
                "http://localhost:44301",
                "https://localhost:7001",
                "http://localhost:7000",
                "https://localhost:8080",
                "http://localhost:8080"
            };

            foreach (var url in possibleUrls)
            {
                try
                {
                    using var client = new HttpClient();
                    client.Timeout = TimeSpan.FromSeconds(2);
                    var response = client.GetAsync($"{url}/api/requests").GetAwaiter().GetResult();
                    if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        // Сервер отвечает, даже если вернул 404
                        return url;
                    }
                }
                catch
                {
                    // Продолжаем проверять другие URL
                }
            }

            // Если ничего не найдено, возвращаем значение по умолчанию
            return "http://localhost:5000";
        }

        public async Task<List<Request>> GetAllRequestsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/requests");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Request>>(json, _jsonOptions) ?? new List<Request>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Не удалось подключиться к API серверу. Убедитесь, что сервер запущен.\nURL: {_baseUrl}\nОшибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения заявок: {ex.Message}");
            }
        }

        public async Task<Request> CreateRequestAsync(Request request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_baseUrl}/api/requests", content);
                response.EnsureSuccessStatusCode();
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Request>(responseJson, _jsonOptions) ?? request;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Не удалось подключиться к API серверу. Убедитесь, что сервер запущен.\nОшибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания заявки: {ex.Message}");
            }
        }

        public async Task<bool> UpdateRequestAsync(Guid id, Request request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_baseUrl}/api/requests/{id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления заявки: {ex.Message}");
            }
        }

        public async Task<bool> DeleteRequestAsync(Guid id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/api/requests/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления заявки: {ex.Message}");
            }
        }

        public async Task<bool> ChangeStatusAsync(Guid id, string status)
        {
            try
            {
                var json = JsonSerializer.Serialize(status, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_baseUrl}/api/requests/{id}/status", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка изменения статуса: {ex.Message}");
            }
        }

        public async Task<RequestStatistics> GetStatisticsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/requests/statistics");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<RequestStatistics>(json, _jsonOptions) ?? new RequestStatistics();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения статистики: {ex.Message}");
            }
        }

        public async Task<bool> AddResponseAsync(Guid id, string response)
        {
            try
            {
                var json = JsonSerializer.Serialize(response, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var httpResponse = await _httpClient.PutAsync($"{_baseUrl}/api/requests/{id}/response", content);
                return httpResponse.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления ответа: {ex.Message}");
            }
        }
    }

    public class RequestStatistics
    {
        public int Total { get; set; }
        public int New { get; set; }
        public int InProgress { get; set; }
        public int Resolved { get; set; }
        public int Cancelled { get; set; }
    }

    public class Request
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "New";
        public string Priority { get; set; } = "Normal";
        public string SupportResponse { get; set; } = string.Empty;

        public string GetStatusName()
        {
            return Status switch
            {
                "New" => "Новая",
                "InProgress" => "В работе",
                "Resolved" => "Выполнена",
                "Cancelled" => "Отменена",
                _ => "Неизвестно"
            };
        }

        public string GetPriorityName()
        {
            return Priority switch
            {
                "Low" => "Низкий",
                "Normal" => "Обычный",
                "High" => "Высокий",
                "Critical" => "Критический",
                _ => "Обычный"
            };
        }
    }
}