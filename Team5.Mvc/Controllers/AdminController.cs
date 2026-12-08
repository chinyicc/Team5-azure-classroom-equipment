using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using Team5.Mvc.Models;

namespace Team5.Mvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(IHttpClientFactory httpClientFactory) : Controller
{
    private readonly JsonSerializerOptions _jsonOptions =
        new(JsonSerializerDefaults.Web);

    [HttpGet]
    public async Task<IActionResult> ResourceManagement(
        string? search,
        string? type,
        string? status)
    {
        var resources = new List<ResourceViewModel>();

        try
        {
            using var client = await CreateApiClientAsync();
            using var response = await client.GetAsync("api/resources");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ApiError = await GetApiError(response);
                return View(resources);
            }

            resources = await response.Content
                .ReadFromJsonAsync<List<ResourceViewModel>>(_jsonOptions) ?? [];

            if (!string.IsNullOrWhiteSpace(search))
            {
                resources = resources.Where(resource =>
                    resource.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    resource.Id.ToString().Contains(search)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                resources = resources.Where(resource =>
                    string.Equals(resource.Type, type, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                resources = resources.Where(resource =>
                    string.Equals(resource.Status, status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiError = "Could not connect to the API.";
        }

        return View(resources);
    }

    [HttpGet]
    public IActionResult CreateResource()
    {
        return View(new ResourceFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateResource(ResourceFormViewModel resource)
    {
        if (!ModelState.IsValid)
        {
            return View(resource);
        }

        using var client = await CreateApiClientAsync();
        using var response = await client.PostAsJsonAsync(
            "api/resources", resource, _jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await GetApiError(response));
            return View(resource);
        }

        TempData["Success"] = "Resource created successfully.";
        return RedirectToAction(nameof(ResourceManagement));
    }

    [HttpGet]
    public async Task<IActionResult> EditResource(int id)
    {
        using var client = await CreateApiClientAsync();
        using var response = await client.GetAsync($"api/resources/{id}");

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await GetApiError(response);
            return RedirectToAction(nameof(ResourceManagement));
        }

        var resource = await response.Content
            .ReadFromJsonAsync<ResourceFormViewModel>(_jsonOptions);

        if (resource is null)
        {
            return NotFound();
        }

        return View(resource);
    }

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

        var updateData = new
        {
            resource.Name,
            resource.Description,
            resource.Type,
            resource.Capacity,
            resource.Specifications
        };

        using var client = await CreateApiClientAsync();
        using var response = await client.PutAsJsonAsync(
            $"api/resources/{id}", updateData, _jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await GetApiError(response));
            return View(resource);
        }

        TempData["Success"] = "Resource updated successfully.";
        return RedirectToAction(nameof(ResourceManagement));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResource(int id)
    {
        using var client = await CreateApiClientAsync();
        using var response = await client.DeleteAsync($"api/resources/{id}");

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

    [HttpGet]
    public async Task<IActionResult> ReservationManagement(
        CancellationToken cancellationToken)
    {
        try
        {
            using var client = await CreateApiClientAsync();
            using var response = await client.GetAsync(
                "api/reservations", cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await HttpContext.SignOutAsync("Cookies");
                return Challenge();
            }

            if (response.IsSuccessStatusCode)
            {
                var reservations = await response.Content
                    .ReadFromJsonAsync<List<ReservationRowViewModel>>(
                        _jsonOptions, cancellationToken) ?? [];

                return View(reservations
                    .OrderByDescending(reservation => reservation.StartTime)
                    .ToList());
            }

            ViewData["ReservationError"] = "The reservation list could not be loaded.";
        }
        catch (HttpRequestException)
        {
            ViewData["ReservationError"] = "Could not connect to the reservation API.";
        }

        return View(new List<ReservationRowViewModel>());
    }

    private async Task<HttpClient> CreateApiClientAsync()
    {
        var apiCookie = await HttpContext.GetTokenAsync("CampusApiCookie");
        var client = httpClientFactory.CreateClient("CampusApi");

        if (!string.IsNullOrEmpty(apiCookie))
        {
            client.DefaultRequestHeaders.Add("Cookie", apiCookie);
        }

        return client;
    }

    private static async Task<string> GetApiError(HttpResponseMessage response)
    {
        var message = await response.Content.ReadAsStringAsync();

        return string.IsNullOrWhiteSpace(message)
            ? $"API error: {(int)response.StatusCode}"
            : message;
    }
}