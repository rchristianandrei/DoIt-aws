using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace backend_doit.Controllers;

[ApiController]
[Route("bff")]
public class AuthController(IConfiguration config, IHttpClientFactory http) : ControllerBase
{
    private string AppUrl => config["App:Url"]!.TrimEnd('/');

    [HttpGet("login")]
    public IActionResult Login()
    {
        return Challenge(
            new AuthenticationProperties { RedirectUri = $"{AppUrl}/" },
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var domain = config["Cognito:Domain"]!.TrimEnd('/');
        var clientId = config["Cognito:ClientId"]!;
        var clientSecret = config["Cognito:ClientSecret"]!;

        var refreshToken = await HttpContext.GetTokenAsync("refresh_token");
        if (refreshToken is not null)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{domain}/oauth2/revoke")
            {
                Content = new FormUrlEncodedContent(
                    new Dictionary<string, string> { ["token"] = refreshToken })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")));
            await http.CreateClient().SendAsync(request);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect(
            $"{domain}/logout?client_id={clientId}&logout_uri={Uri.EscapeDataString($"{AppUrl}/login")}");
    }
}
