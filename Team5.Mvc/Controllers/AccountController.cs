using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;
using Team5.Mvc.Models;

namespace Team5.Mvc.Controllers
{
    [AllowAnonymous]
    public class AccountController(IHttpClientFactory httpClientFactory) : Controller
    {
        // GET /Booking/Login
        [HttpGet("/Booking/Login")]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToLocal(returnUrl);
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST /Booking/Login
        [HttpPost("/Booking/Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var client = httpClientFactory.CreateClient("CampusApi");
                using var response = await client.PostAsJsonAsync(
                    "api/auth/login", new { model.Email, model.Password }, cancellationToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    ModelState.AddModelError("", "Too many failed attempts. Your account is locked for 15 minutes.");
                    return View(model);
                }

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "Sign-in is temporarily unavailable. Please try again later.");
                    return View(model);
                }

                var user = await response.Content.ReadFromJsonAsync<ApiUser>(cancellationToken);

                string? apiCookie = null;
                if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
                {
                    apiCookie = cookies.FirstOrDefault(cookie =>
                        cookie.StartsWith(".AspNetCore.Identity.Application="));
                }

                if (user is null || apiCookie is null)
                {
                    ModelState.AddModelError("", "The API did not return a sign-in session.");
                    return View(model);
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Name, user.FullName)
                };

                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var identity = new ClaimsIdentity(claims, "Cookies");
                var properties = new AuthenticationProperties();

                properties.StoreTokens(new[]
                {
                    new AuthenticationToken
                    {
                        Name = "CampusApiCookie",
                        Value = apiCookie.Split(';', 2)[0]
                    }
                });

                await HttpContext.SignInAsync(
                    "Cookies", new ClaimsPrincipal(identity), properties);

                return RedirectToLocal(model.ReturnUrl);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Could not connect to the server. Please try again later.");
                return View(model);
            }
        }

        // POST /Account/Logout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var apiCookie = await HttpContext.GetTokenAsync("CampusApiCookie");

            if (!string.IsNullOrEmpty(apiCookie))
            {
                try
                {
                    // End the API session too, so the API cookie can't be reused.
                    using var client = httpClientFactory.CreateClient("CampusApi");
                    using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");
                    request.Headers.Add("Cookie", apiCookie);
                    using var _ = await client.SendAsync(request, cancellationToken);
                }
                catch (HttpRequestException)
                {
                    // API unreachable: still sign out of the website.
                }
            }

            await HttpContext.SignOutAsync("Cookies");
            TempData["SignedOut"] = "You have been signed out.";
            return RedirectToAction(nameof(Login));
        }

        // GET /Account/AccessDenied : signed in, but the page needs another role (e.g. a student on an admin page)
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Only go back to pages on this website (blocks links like ?returnUrl=https://evil.example).
        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Booking");
        }

        private sealed record ApiUser(string Id, string FullName, string[] Roles);
    }
}