using System.Security.Claims;
using System.Text;
using Application.Auth;
using Application.Auth.Commands;
using FluentValidation;
using Infrastructure;
using Infrastructure.Authentication;
using Infrastructure.Identity;
using Infrastructure.Seed;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MojBasket.Components;
using MojBasket.Infrastruktura;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
var uKontejneru = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
if (port is not null || uKontejneru)
    builder.WebHost.UseUrls($"http://0.0.0.0:{port ?? "80"}");

builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);

var applicationAssembly = typeof(LoginCommand).Assembly;
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));
builder.Services.AddValidatorsFromAssembly(applicationAssembly);

builder.Services.AddIdentityCore<Korisnik>(o =>
    {
        o.Password.RequiredLength = 6;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<MojBasketContext>()
    .AddErrorDescriber<SrpskiIdentityErrorDescriber>();

var jwt = builder.Configuration.GetSection(JwtOptions.Sekcija).Get<JwtOptions>() ?? new JwtOptions();
if (jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key mora imati najmanje 32 znaka (podesi varijablu okruženja Jwt__Key).");

const string Kombinovano = "Kombinovano";
builder.Services.AddAuthentication(o =>
    {
        o.DefaultScheme = Kombinovano;
        o.DefaultChallengeScheme = Kombinovano;
    })
    .AddPolicyScheme(Kombinovano, Kombinovano, o =>
    {
        o.ForwardDefaultSelector = ctx =>
        {
            var zaglavlje = ctx.Request.Headers.Authorization.ToString();
            var tokenUUpitu = ctx.Request.Path.StartsWithSegments("/hub") && ctx.Request.Query.ContainsKey("access_token");
            return zaglavlje.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || tokenUUpitu
                ? JwtBearerDefaults.AuthenticationScheme
                : CookieAuthenticationDefaults.AuthenticationScheme;
        };
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o =>
    {
        o.LoginPath = "/prijava";
        o.AccessDeniedPath = "/zabranjeno";
        o.Cookie.Name = "MojBasket";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.Events.OnRedirectToLogin = ctx => Odbij(ctx, StatusCodes.Status401Unauthorized);
        o.Events.OnRedirectToAccessDenied = ctx => Odbij(ctx, StatusCodes.Status403Forbidden);
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(10),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
        };
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) && ctx.HttpContext.Request.Path.StartsWithSegments("/hub"))
                    ctx.Token = token;
                return Task.CompletedTask;
            },
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSignalR();

builder.Services.AddSingleton<Obavestavac>();
builder.Services.AddSingleton<Application.Abstractions.IObavestavac>(sp => sp.GetRequiredService<Obavestavac>());
builder.Services.AddSingleton<Posrednik>();
builder.Services.AddHostedService<ObavestavacPosao>();
builder.Services.AddHostedService<CistacRezervacija>();

var app = builder.Build();

await BazaInicijalizator.InicijalizujAsync(app.Services, app.Configuration);

app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapPost("/auth/prijava", async (HttpContext http, Posrednik posrednik,
    [FromForm] string? email, [FromForm] string? lozinka) =>
{
    try
    {
        var korisnik = await posrednik.Posalji(new LoginCommand(email ?? "", lozinka ?? ""));
        await PrijaviKolacicem(http, korisnik);
        return Results.Redirect("/");
    }
    catch (Exception e) when (e is Application.Exceptions.AuthException or ValidationException)
    {
        return Results.Redirect("/prijava?greska=true");
    }
});

app.MapPost("/auth/registracija", async (HttpContext http, Posrednik posrednik,
    [FromForm] string? ime, [FromForm] string? prezime, [FromForm] string? email, [FromForm] string? lozinka) =>
{
    try
    {
        await posrednik.Posalji(new RegisterCommand(email ?? "", lozinka ?? "", ime ?? "", prezime ?? ""));
        var korisnik = await posrednik.Posalji(new LoginCommand(email ?? "", lozinka ?? ""));
        await PrijaviKolacicem(http, korisnik);
        return Results.Redirect("/");
    }
    catch (ValidationException e)
    {
        var poruka = Uri.EscapeDataString(string.Join(" ", e.Errors.Select(x => x.ErrorMessage).Distinct()));
        return Results.Redirect($"/registracija?greska={poruka}");
    }
});

app.MapPost("/auth/odjava", async (HttpContext http, IAntiforgery zastita) =>
{
    if (!await zastita.IsRequestValidAsync(http)) return Results.BadRequest();
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/prijava");
});

app.MapControllers();
app.MapHub<MojBasket.Hubs.UtakmicaHub>("/hub/utakmice");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();

static Task Odbij(RedirectContext<CookieAuthenticationOptions> ctx, int status)
{
    if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/hub"))
        ctx.Response.StatusCode = status;
    else
        ctx.Response.Redirect(ctx.RedirectUri);
    return Task.CompletedTask;
}

static Task PrijaviKolacicem(HttpContext http, PrijavaDto k)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, k.Id),
        new(ClaimTypes.Name, k.Ime),
    };
    claims.AddRange(k.Uloge.Select(u => new Claim(ClaimTypes.Role, u)));
    var identitet = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identitet));
}
