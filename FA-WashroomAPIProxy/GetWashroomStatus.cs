using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace FA_WashroomAPIProxy
{
    public class GetWashroomStatus
    {
        private readonly ILogger<GetWashroomStatus> _logger;
        // Best Practice: Static HttpClient prevents "socket exhaustion" by reusing connections
        private static readonly HttpClient _httpClient = new HttpClient();

        public GetWashroomStatus(ILogger<GetWashroomStatus> logger)
        {
            _logger = logger;
        }

        [Function("GetWashroomStatus")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            _logger.LogInformation("Processing washroom status request.");

            // 1. Get ID from Query String
            string? id = req.Query["id"];

            // 2. Security Validation 
            // Only allow letters, numbers, hyphens, and underscores. 
            // This blocks malicious paths like "../../windows/system32"
            if (string.IsNullOrEmpty(id) || !Regex.IsMatch(id, "^[a-zA-Z0-9-_]+$"))
            {
                _logger.LogWarning("Invalid ID attempt: {id}", id);
                return new BadRequestObjectResult("Invalid ID format.");
            }

            // 3. Get Secret URL from Environment Variables (Server Side)
            string? baseUrl = Environment.GetEnvironmentVariable("BLOB_STORAGE_URL");

            if (string.IsNullOrEmpty(baseUrl))
            {
                _logger.LogError("Configuration missing: BLOB_STORAGE_URL is null.");
                return new StatusCodeResult(500); // Internal Server Error
            }

            // Clean up URL to prevent double slashes if the env var has a trailing slash
            string fileUrl = $"{baseUrl.TrimEnd('/')}/{id}.json";

            try
            {
                // 4. Fetch the data securely
                // The user never sees this request; it happens server-to-server.
                string jsonContent = await _httpClient.GetStringAsync(fileUrl);
                return new OkObjectResult(jsonContent);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning("File not found or error: {url}. Error: {error}", fileUrl, ex.Message);
                return new NotFoundObjectResult("Status not found.");
            }
        }
    }
}