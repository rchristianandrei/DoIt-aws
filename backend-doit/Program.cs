using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);
var cognito = builder.Configuration.GetSection("Cognito");
var clientId = cognito["ClientId"]!;
var clientSecret = cognito["ClientSecret"]!;
var domain = cognito["Domain"]!.TrimEnd('/');
var appUrl = builder.Configuration["App:Url"]!.TrimEnd('/'); // the Next.js URL

builder.Services.AddHttpClient();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "doit.session";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = TimeSpan.FromDays(30);
        o.SlidingExpiration = true;
        // API calls should get 401, not a redirect
        o.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    })
    .AddOpenIdConnect(o =>
    {
        o.Authority = $"https://cognito-idp.{cognito["Region"]}.amazonaws.com/{cognito["UserPoolId"]}";
        o.ClientId = clientId;
        o.ClientSecret = clientSecret;
        o.ResponseType = OpenIdConnectResponseType.Code;
        o.ResponseMode = OpenIdConnectResponseMode.Query;
        o.MapInboundClaims = false;
        o.Scope.Clear();
        o.Scope.Add("openid");
        o.Scope.Add("email");
        o.CorrelationCookie.SameSite = SameSiteMode.Lax;
        o.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.NonceCookie.SameSite = SameSiteMode.Lax;
        o.NonceCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.Events.OnRedirectToIdentityProvider = ctx =>
        {
            // send the user back through the Next.js proxy
            ctx.ProtocolMessage.RedirectUri = $"{appUrl}/signin-oidc";
            return Task.CompletedTask;
        };
        o.Events.OnTokenValidated = ctx =>
        {
            ctx.Properties!.IsPersistent = true; // survives closing the browser
            // keep only the refresh token, so sign-out can revoke it
            ctx.Properties.StoreTokens([new AuthenticationToken
            {
                Name = "refresh_token",
                Value = ctx.TokenEndpointResponse!.RefreshToken
            }]);
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();