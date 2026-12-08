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
        [HttpGet("/Booking/Login")]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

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
                    "api/auth/login", model, cancellationToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    ModelState.AddModelError("", "Too many attempts. Try again in 15 minutes.");
                    return View(model);
                }

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "Sign-in is temporarily unavailable.");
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

                return RedirectToAction("Index", "Booking");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Could not connect to the API.");
                return View(model);
            }
        }

        private sealed record ApiUser(string Id, string FullName, string[] Roles);
    }
}
