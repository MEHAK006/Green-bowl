using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using GreenBowlFoods.Web.Services;
using GreenBowlFoods.Web.Models.ApiDtos;
using System.Security.Claims;

namespace GreenBowlFoods.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IAuthApiService _authApiService;

        public AccountController(ILogger<AccountController> logger, IAuthApiService authApiService)
        {
            _logger = logger;
            _authApiService = authApiService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Username and password are required");
                return View();
            }

            try
            {
                var loginRequest = new LoginRequest { Username = username, Password = password };
                var loginResponse = await _authApiService.LoginAsync(loginRequest);

                if (loginResponse != null)
                {
                    // Store token in session
                    HttpContext.Session.SetString("jwt_token", loginResponse.Token);
                    HttpContext.Session.SetString("user_id", loginResponse.UserId.ToString());
                    HttpContext.Session.SetString("username", loginResponse.Username);
                    HttpContext.Session.SetString("user_role", loginResponse.Role);

                    // Create authentication claims
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, loginResponse.UserId.ToString()),
                        new Claim(ClaimTypes.Name, loginResponse.Username),
                        new Claim(ClaimTypes.Email, loginResponse.Email),
                        new Claim(ClaimTypes.Role, loginResponse.Role)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    _logger.LogInformation($"User {username} logged in successfully");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password");
                    return View();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during login for user: {username}");
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword, string? username = null, string? firstName = null, string? lastName = null, string role = "ViewOnly", string department = "General")
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("password", "Passwords do not match");
                return View();
            }

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and password are required");
                return View();
            }

            // Derive username and name from email when not provided (form only has email/password)
            var derivedUsername = !string.IsNullOrEmpty(username) ? username : email;
            var derivedFirstName = !string.IsNullOrEmpty(firstName) ? firstName : (email.Contains('@') ? email.Split('@')[0] : email);
            var derivedLastName = lastName ?? string.Empty;

            try
            {
                var registerRequest = new RegisterRequest
                {
                    Username = derivedUsername,
                    Email = email,
                    Password = password,
                    FirstName = derivedFirstName,
                    LastName = derivedLastName,
                    Role = role,
                    Department = department
                };

                var registerResponse = await _authApiService.RegisterAsync(registerRequest);

                if (registerResponse != null)
                {
                    _logger.LogInformation($"User {derivedUsername} registered successfully");
                    TempData["SuccessMessage"] = "Registration successful! Please login with your credentials.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Registration failed. Please try again.");
                    return View();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during registration for: {derivedUsername}");
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            _logger.LogInformation("User logged out");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
