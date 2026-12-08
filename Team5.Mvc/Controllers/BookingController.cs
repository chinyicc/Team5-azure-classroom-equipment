using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Team5.Mvc.Models;

namespace Team5.Mvc.Controllers;

[Authorize]
public class BookingController(IHttpClientFactory httpClientFactory) : Controller
{
    private static readonly TimeZoneInfo CampusTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Mine(CancellationToken cancellationToken)
    {
        using var client = await CreateApiClientAsync();

        if (client is null)
        {
            return await SignInAgainAsync();
        }

        try
        {
            using var response = await client.GetAsync("api/reservations/mine", cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await SignInAgainAsync();
            }

            if (response.IsSuccessStatusCode)
            {
                var reservations = await response.Content.ReadFromJsonAsync<List<ReservationRowViewModel>>(
                    cancellationToken: cancellationToken) ?? [];

                return View(reservations.OrderByDescending(item => item.StartTime).ToList());
            }

            ViewData["ReservationError"] = "Your reservations could not be loaded.";
        }
        catch (HttpRequestException)
        {
            ViewData["ReservationError"] = "Could not connect to the reservation API.";
        }

        return View(Array.Empty<ReservationRowViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? type,
        string? status,
        int resourceId,
        CancellationToken cancellationToken)
    {
        var model = new BookingPageViewModel
        {
            Search = search?.Trim(),
            Type = type,
            Status = status
        };

        using var client = await CreateApiClientAsync();

        if (client is null)
        {
            return await SignInAgainAsync();
        }

        try
        {
            using var response = await client.GetAsync("api/resources", cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await SignInAgainAsync();
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewData["ResourceError"] = "The resource list could not be loaded.";
                return View(model);
            }

            var resources = await response.Content
                .ReadFromJsonAsync<List<ResourceViewModel>>(
                    cancellationToken: cancellationToken) ?? [];

            var searchText = model.Search?.ToLowerInvariant();

            foreach (var resource in resources)
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    bool nameMatches = resource.Name.ToLowerInvariant().Contains(searchText);
                    bool idMatches = resource.Id.ToString().Contains(searchText);

                    if (!nameMatches && !idMatches)
                    {
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(type) && resource.Type != type)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(status) && resource.Status != status)
                {
                    continue;
                }

                model.Resources.Add(resource);

                if (resource.Id == resourceId && resource.Status == "Available")
                {
                    model.ResourceId = resource.Id;
                }
            }
        }
        catch (HttpRequestException)
        {
            ViewData["ResourceError"] = "Could not connect to the resource API.";
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(
        BookingPageViewModel model,
        CancellationToken cancellationToken)
    {
        IActionResult BackToBooking() => RedirectToAction(nameof(Index), new
        {
            search = model.Search,
            type = model.Type,
            status = model.Status,
            resourceId = model.ResourceId
        });

        if (!ModelState.IsValid ||
            model.ResourceIds.Count == 0 ||
            model.Date is not DateOnly date ||
            model.StartTime is not TimeOnly start ||
            model.EndTime is not TimeOnly end)
        {
            TempData["BookingError"] = "Select a resource and enter a date, start time, and end time.";
            return BackToBooking();
        }

        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
            start < new TimeOnly(8, 0) ||
            end > new TimeOnly(18, 0))
        {
            TempData["BookingError"] =
                "Choose a weekday between 8:00 a.m. and 6:00 p.m. Toronto time.";
            return BackToBooking();
        }

        var localStart = date.ToDateTime(start);
        var localEnd = date.ToDateTime(end);

        if (CampusTimeZone.IsInvalidTime(localStart) ||
            CampusTimeZone.IsInvalidTime(localEnd) ||
            CampusTimeZone.IsAmbiguousTime(localStart) ||
            CampusTimeZone.IsAmbiguousTime(localEnd))
        {
            TempData["BookingError"] = "Choose times outside the daylight saving changeover.";
            return BackToBooking();
        }

        var startTime = TimeZoneInfo.ConvertTimeToUtc(localStart, CampusTimeZone);
        var endTime = TimeZoneInfo.ConvertTimeToUtc(localEnd, CampusTimeZone);

        if (startTime <= DateTime.UtcNow)
        {
            TempData["BookingError"] = "Choose a start time in the future.";
            return BackToBooking();
        }

        if (endTime <= startTime)
        {
            TempData["BookingError"] = "The end time must be after the start time.";
            return BackToBooking();
        }

        using var client = await CreateApiClientAsync();

        if (client is null)
        {
            return await SignInAgainAsync();
        }

        try
        {
            using var response = await client.PostAsJsonAsync("api/reservations/batch", new
            {
                model.ResourceIds,
                StartTime = startTime,
                EndTime = endTime
            }, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await SignInAgainAsync();
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["BookingSuccess"] = "All selected resources are reserved.";
                return RedirectToAction(nameof(Mine));
            }

            TempData["BookingError"] = response.StatusCode switch
            {
                HttpStatusCode.Conflict => "A selected resource is unavailable for that time. No reservations were made.",
                HttpStatusCode.NotFound => "This resource could not be found.",
                HttpStatusCode.BadRequest => "The API rejected the reservation. Check your date and times.",
                _ => "The reservation could not be saved."
            };
        }
        catch (HttpRequestException)
        {
            TempData["BookingError"] = "Could not connect to the reservation API.";
        }

        return BackToBooking();
    }

    // POST /Booking/Cancel/5 : a member cancels one of their own reservations.
    // The API checks that the reservation belongs to this user (403 otherwise).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        using var client = await CreateApiClientAsync();

        if (client is null)
        {
            return await SignInAgainAsync();
        }

        try
        {
            using var response = await client.PostAsync($"api/reservations/{id}/cancel", null, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await SignInAgainAsync();
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["BookingSuccess"] = "Your reservation was cancelled.";
            }
            else
            {
                TempData["BookingError"] = response.StatusCode switch
                {
                    HttpStatusCode.Conflict => "This reservation can no longer be cancelled.",
                    HttpStatusCode.Forbidden => "You can only cancel your own reservations.",
                    HttpStatusCode.NotFound => "This reservation could not be found.",
                    _ => "The reservation could not be cancelled."
                };
            }
        }
        catch (HttpRequestException)
        {
            TempData["BookingError"] = "Could not connect to the reservation API.";
        }

        return RedirectToAction(nameof(Mine));
    }

    private async Task<HttpClient?> CreateApiClientAsync()
    {
        var apiCookie = await HttpContext.GetTokenAsync("CampusApiCookie");

        if (string.IsNullOrEmpty(apiCookie))
        {
            return null;
        }

        var client = httpClientFactory.CreateClient("CampusApi");
        client.DefaultRequestHeaders.Add("Cookie", apiCookie);

        return client;
    }

    private async Task<IActionResult> SignInAgainAsync()
    {
        await HttpContext.SignOutAsync("Cookies");
        return Challenge();
    }
}
