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
    private const string ConnectionError = "Could not connect to the API. Please try again later.";

    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    // ======================= Resources =======================

    [HttpGet]
    public async Task<IActionResult> ResourceManagement(string? search, string? type, string? status)
    {
        var resources = new List<ResourceViewModel>();

        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.GetAsync("api/resources");

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ApiError = await GetApiError(response);
                return View(resources);
            }

            resources = await response.Content.ReadFromJsonAsync<List<ResourceViewModel>>(_jsonOptions) ?? [];
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiError = ConnectionError;
            return View(resources);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            resources = resources.Where(resource =>
                resource.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                resource.Id.ToString().Contains(search)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            resources = resources.Where(resource =>
                string.Equals(resource.Type, type, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            resources = resources.Where(resource =>
                string.Equals(resource.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return View(resources.OrderBy(resource => resource.Id).ToList());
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
        if (!ModelState.IsValid) return View(resource);

        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.PostAsJsonAsync("api/resources", new
            {
                resource.Name,
                resource.Description,
                resource.Type,
                resource.Capacity,
                resource.Specifications,
                resource.Status
            }, _jsonOptions);

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await GetApiError(response));
                return View(resource);
            }
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, ConnectionError);
            return View(resource);
        }

        TempData["Success"] = $"\"{resource.Name}\" was created.";
        return RedirectToAction(nameof(ResourceManagement));
    }

    [HttpGet]
    public async Task<IActionResult> EditResource(int id)
    {
        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.GetAsync($"api/resources/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await GetApiError(response);
                return RedirectToAction(nameof(ResourceManagement));
            }

            var resource = await response.Content.ReadFromJsonAsync<ResourceFormViewModel>(_jsonOptions);
            return resource is null ? NotFound() : View(resource);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = ConnectionError;
            return RedirectToAction(nameof(ResourceManagement));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditResource(int id, ResourceFormViewModel resource)
    {
        resource.Id = id;
        if (!ModelState.IsValid) return View(resource);

        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            // 1. Name, description, type, capacity, specifications
            using var updateResponse = await client.PutAsJsonAsync($"api/resources/{id}", new
            {
                resource.Name,
                resource.Description,
                resource.Type,
                resource.Capacity,
                resource.Specifications
            }, _jsonOptions);

            if (updateResponse.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (!updateResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await GetApiError(updateResponse));
                return View(resource);
            }

            // 2. Availability (has its own endpoint in the API)
            using var statusResponse = await client.PatchAsJsonAsync($"api/resources/{id}/status",
                new { resource.Status }, _jsonOptions);

            if (!statusResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await GetApiError(statusResponse));
                return View(resource);
            }
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, ConnectionError);
            return View(resource);
        }

        TempData["Success"] = $"\"{resource.Name}\" was updated.";
        return RedirectToAction(nameof(ResourceManagement));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResource(int id)
    {
        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.DeleteAsync($"api/resources/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"Resource {id} was deleted.";
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Error"] = $"Resource {id} has reservation history and can't be deleted. " +
                                    "Edit it and set its status to Unavailable instead.";
            }
            else
            {
                TempData["Error"] = await GetApiError(response);
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = ConnectionError;
        }

        return RedirectToAction(nameof(ResourceManagement));
    }

    // ===================== Reservations ======================

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> ReservationManagement(
        string? search,
        string? status,
        CancellationToken cancellationToken)
    {
        ViewData["Search"] = search;
        ViewData["Status"] = status;
        var reservations = new List<ReservationRowViewModel>();

        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.GetAsync("api/reservations", cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ApiError = await GetApiError(response);
                return View(reservations);
            }

            reservations = await response.Content
                .ReadFromJsonAsync<List<ReservationRowViewModel>>(_jsonOptions, cancellationToken) ?? [];
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiError = ConnectionError;
            return View(reservations);
        }

        // Summary counts use the full list, before filtering.
        ViewData["ConfirmedCount"] = reservations.Count(r => r.Status == "Confirmed");
        ViewData["CompletedCount"] = reservations.Count(r => r.Status == "Completed");
        ViewData["CancelledCount"] = reservations.Count(r => r.Status == "Cancelled");

        if (!string.IsNullOrWhiteSpace(search))
        {
            reservations = reservations.Where(r =>
                (r.ResourceName ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.UserId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Id.ToString() == search.Trim()).ToList();
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(r =>
                string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return View(reservations.OrderByDescending(r => r.StartTime).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CancelReservation(int id, string? search, string? status) =>
        ReservationActionAsync(id, "cancel", $"Reservation {id} was cancelled.", search, status);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CompleteReservation(int id, string? search, string? status) =>
        ReservationActionAsync(id, "complete", $"Reservation {id} was marked as completed.", search, status);

    // POST api/reservations/{id}/cancel or /complete, then back to the list with the same filters.
    private async Task<IActionResult> ReservationActionAsync(
        int id, string action, string successMessage, string? search, string? status)
    {
        using var client = await CreateApiClientAsync();
        if (client is null) return await SignInAgainAsync();

        try
        {
            using var response = await client.PostAsync($"api/reservations/{id}/{action}", null);

            if (response.StatusCode == HttpStatusCode.Unauthorized) return await SignInAgainAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = successMessage;
            }
            else
            {
                TempData["Error"] = await GetApiError(response);
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = ConnectionError;
        }

        return RedirectToAction(nameof(ReservationManagement), new { search, status });
    }

    // ======================== Helpers ========================

    // HttpClient that sends the user's API login cookie, or null if the session has no API cookie.
    private async Task<HttpClient?> CreateApiClientAsync()
    {
        var apiCookie = await HttpContext.GetTokenAsync("CampusApiCookie");
        if (string.IsNullOrEmpty(apiCookie)) return null;

        var client = httpClientFactory.CreateClient("CampusApi");
        client.DefaultRequestHeaders.Add("Cookie", apiCookie);
        return client;
    }

    // The API session expired: sign out of the website and go to the sign-in page.
    private async Task<IActionResult> SignInAgainAsync()
    {
        await HttpContext.SignOutAsync("Cookies");
        return Challenge();
    }

    // Turns the API's error response into a readable sentence.
    // The API sends ProblemDetails ({"title": "..."}), validation errors ({"errors": {...}}) or a plain JSON string.
    private static async Task<string> GetApiError(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var document = JsonDocument.Parse(body);
                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                {
                    return root.GetString()!;
                }

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = errors.EnumerateObject()
                            .SelectMany(field => field.Value.EnumerateArray())
                            .Select(message => message.GetString())
                            .Where(message => !string.IsNullOrWhiteSpace(message))
                            .ToList();

                        if (messages.Count > 0) return string.Join(" ", messages);
                    }

                    if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                    {
                        return title.GetString()!;
                    }
                }
            }
            catch (JsonException)
            {
                return body; // plain text
            }
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Forbidden => "You don't have permission to do this.",
            HttpStatusCode.NotFound => "The item could not be found.",
            _ => $"The server returned an error ({(int)response.StatusCode})."
        };
    }
}