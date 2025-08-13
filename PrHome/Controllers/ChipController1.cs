using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PrHome.Models;

namespace PrHome.Controllers
{
    public class ChipController1 : Controller
    {
        private readonly HttpClient _httpClient;

        public ChipController1(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ProxyApi");
        }

        public async Task<ActionResult> Index(int id)
        {
            var response = await _httpClient.GetAsync($"proxy/chips/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"Error {response.StatusCode}: {await response.Content.ReadAsStringAsync()}";
                return View(null);
            }

            var content = await response.Content.ReadAsStringAsync();

            var chip = JsonSerializer.Deserialize<Chip>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(chip);
        }

    }
}