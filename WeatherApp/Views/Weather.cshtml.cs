using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Pages
{
    public class WeatherModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public string City { get; set; }

        public WeatherApiResponse WeatherData { get; set; }
        public string ErrorMessage { get; set; }

        public WeatherModel(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        // Этот метод будет вызываться при отправке формы
        public async Task OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(City))
            {
                ErrorMessage = "Пожалуйста, введите название города.";
                return;
            }

            var apiKey = _configuration["OpenWeatherMap:ApiKey"];
            var httpClient = _httpClientFactory.CreateClient();
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={City}&appid={apiKey}&units=metric&lang=ru";

            try
            {
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var jsonString = await response.Content.ReadAsStringAsync();
                WeatherData = JsonSerializer.Deserialize<WeatherApiResponse>(jsonString);
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = "Не удалось получить данные. Пожалуйста, проверьте название города.";
            }
            catch (JsonException)
            {
                ErrorMessage = "Ошибка при обработке данных. Попробуйте еще раз.";
            }
        }
    }
}