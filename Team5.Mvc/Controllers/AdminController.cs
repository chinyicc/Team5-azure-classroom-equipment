
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;
using Team5.Mvc.Models;

namespace Team5.Mvc.Controllers;

public class AdminController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    private readonly JsonSerializerOptions _jsonOptions =
        new(JsonSerializerDefaults.Web);

    public AdminController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private HttpClient CreateApiClient()
    {
        var client = _httpClientFactory.CreateClient();

        var apiBaseUrl = _configuration["ApiBaseUrl"];

        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            throw new InvalidOperationException("API URL is not configured.");
        }

        client.BaseAddress = new Uri(apiBaseUrl);

        return client;
    }

    private async Task<string> GetApiError(HttpResponseMessage response)
    {
        var message = await response.Content.ReadAsStringAsync();

        return string.IsNullOrWhiteSpace(message)
            ? $"API error: {(int)response.StatusCode}"
            : message;
    }

    // READ: Get all resources
    [HttpGet]
    public async Task<IActionResult> ResourceManagement(
        string? search,
        string? type,
        string? status)
    {
        var resources = new List<ResourceViewModel>();

        try
        {
            var client = CreateApiClient();

            var response = await client.GetAsync("api/resources");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ApiError = await GetApiError(response);
                return View(resources);
            }

            resources = await response.Content
                .ReadFromJsonAsync<List<ResourceViewModel>>(_jsonOptions)
                ?? new List<ResourceViewModel>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                resources = resources.Where(r =>
                    r.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    r.Id.ToString().Contains(search)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                resources = resources.Where(r =>
                    r.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                resources = resources.Where(r =>
                    r.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiError = "Could not connect to the API.";
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.ApiError = ex.Message;
        }

        return View(resources);
    }

    // READ: Get one resource for editing
    [HttpGet]
    public async Task<IActionResult> EditResource(int id)
    {
        var client = CreateApiClient();

        var response = await client.GetAsync($"api/resources/{id}");

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await GetApiError(response);
            return RedirectToAction(nameof(ResourceManagement));
        }

        var resource = await response.Content
            .ReadFromJsonAsync<ResourceFormViewModel>(_jsonOptions);

        if (resource == null)
        {
            return NotFound();
        }

        return View(resource);
    }

    // CREATE: Display form
    [HttpGet]
    public IActionResult CreateResource()
    {
        return View(new ResourceFormViewModel());
    }

    // CREATE: Send POST request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateResource(
        ResourceFormViewModel resource)
    {
        if (!ModelState.IsValid)
        {
            return View(resource);
        }

        var client = CreateApiClient();

        var response = await client.PostAsJsonAsync(
            "api/resources",
            resource,
            _jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                await GetApiError(response));

            return View(resource);
        }

        TempData["Success"] = "Resource created successfully.";

        return RedirectToAction(nameof(ResourceManagement));
    }

    // UPDATE: Send PUT request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditResource(
        int id,
        ResourceFormViewModel resource)
    {
        if (!ModelState.IsValid)
        {
            return View(resource);
        }

        var client = CreateApiClient();

        var updateData = new
        {
            resource.Name,
            resource.Description,
            resource.Type,
            resource.Capacity,
            resource.Specifications
        };

        var response = await client.PutAsJsonAsync(
            $"api/resources/{id}",
            updateData,
            _jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                await GetApiError(response));

            return View(resource);
        }

        TempData["Success"] = "Resource updated successfully.";

        return RedirectToAction(nameof(ResourceManagement));
    }

    // DELETE: Send DELETE request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResource(int id)
    {
        var client = CreateApiClient();

        var response = await client.DeleteAsync($"api/resources/{id}");

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await GetApiError(response);
        }
        else
        {
            TempData["Success"] = "Resource deleted successfully.";
        }

        return RedirectToAction(nameof(ResourceManagement));
    }
    public IActionResult ReservationManagement()
  {
      return View();
  }
}
