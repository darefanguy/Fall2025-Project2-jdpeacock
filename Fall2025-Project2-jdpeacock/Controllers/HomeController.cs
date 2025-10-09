using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using Fall2025_Project2_jdpeacock.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Fall2025_Project2_jdpeacock.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
            _httpClient = new HttpClient();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet("/search")]
        public async Task<IActionResult> Search(string q)
        {
            _logger.LogInformation("API Key: " + _config["SearchEngine:ApiKey"]);
            _logger.LogInformation("CX: " + _config["SearchEngine:CX"]);

            if (string.IsNullOrWhiteSpace(q))
            {
                _logger.LogWarning("Search query was empty.");
                return BadRequest("Query parameter 'q' is required.");
            }

            var apiKey = _config["SearchEngine:ApiKey"]
                ?? throw new InvalidOperationException("SearchEngine:ApiKey does not exist in the current Configuration");

            var cx = _config["SearchEngine:CX"]
                ?? throw new InvalidOperationException("SearchEngine:CX does not exist in the current Configuration");

            var url = $"https://www.googleapis.com/customsearch/v1?key={apiKey}&cx={cx}&q={q}";

            try
            {
                var response = await _httpClient.GetStringAsync(url);
                return Content(response, "application/json");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching search results from Google API.");
                return StatusCode(500, $"Search error: {ex.Message}");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
