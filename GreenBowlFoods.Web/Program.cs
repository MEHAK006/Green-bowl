using Microsoft.AspNetCore.Authentication.Cookies;
using GreenBowlFoods.Infrastructure.Data;
using GreenBowlFoods.Infrastructure.Repositories;
using GreenBowlFoods.Application.Services;
using GreenBowlFoods.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Database configuration
builder.Services.AddDbContext<GreenBowlDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories and services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<LotGenerationService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<ProductionService>();
builder.Services.AddScoped<QualityService>();
builder.Services.AddScoped<ShippingService>();
builder.Services.AddScoped<TraceabilityService>();

// Register API Services for Backend Integration with proper HttpClient configuration
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? string.Empty;
var isLocalApi = apiBaseUrl.Contains("localhost") || apiBaseUrl.Contains("127.0.0.1");
// Determine API host (scheme + authority) to use as HttpClient.BaseAddress for relative paths
string? apiHost = null;
if (!string.IsNullOrEmpty(apiBaseUrl))
{
    try { apiHost = new Uri(apiBaseUrl).GetLeftPart(UriPartial.Authority); } catch { apiHost = apiBaseUrl; }
}

// Bypass SSL certificate validation for local development or when the API points to localhost
if (builder.Environment.IsDevelopment() || isLocalApi)
{
    var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    };

    // Register typed HttpClients so injected HttpClient instances have BaseAddress set
    builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IInventoryApiService, InventoryApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IProductionApiService, ProductionApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IQualityApiService, QualityApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<ITraceabilityApiService, TraceabilityApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IShipmentApiService, ShipmentApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IReportApiService, ReportApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);

    builder.Services.AddHttpClient<IInvoiceApiService, InvoiceApiService>(client =>
    {
        var configuredBase = builder.Configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(configuredBase))
        {
            if (!configuredBase.EndsWith('/')) configuredBase += '/';
            client.BaseAddress = new Uri(configuredBase);
        }
        else if (!string.IsNullOrEmpty(apiHost))
        {
            if (!apiHost.EndsWith('/')) apiHost += '/';
            client.BaseAddress = new Uri(apiHost);
        }
    }).ConfigurePrimaryHttpMessageHandler(() => handler);
}
else
{
    // Production: use default secure HttpClient
    builder.Services.AddScoped<IAuthApiService, AuthApiService>();
    builder.Services.AddScoped<IInventoryApiService, InventoryApiService>();
    builder.Services.AddScoped<IProductionApiService, ProductionApiService>();
    builder.Services.AddScoped<IQualityApiService, QualityApiService>();
    builder.Services.AddScoped<ITraceabilityApiService, TraceabilityApiService>();
    builder.Services.AddScoped<IShipmentApiService, ShipmentApiService>();
    builder.Services.AddScoped<IReportApiService, ReportApiService>();
    builder.Services.AddScoped<IInvoiceApiService, InvoiceApiService>();
}

// Configure HttpClient defaults to bypass SSL certificate validation in development
if (builder.Environment.IsDevelopment())
{
    builder.Services.ConfigureHttpClientDefaults(httpClientBuilder =>
    {
        httpClientBuilder.ConfigureHttpMessageHandlerBuilder(handlerBuilder =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, certChain, policyErrors) => true;
            handlerBuilder.PrimaryHandler = handler;
        });
    });
}

// Register Business Logic Validation Services
builder.Services.AddScoped<ITemperatureValidationService, TemperatureValidationService>();
builder.Services.AddScoped<ILotNumberGenerationService, LotNumberGenerationService>();
builder.Services.AddScoped<IXRayTestingValidationService, XRayTestingValidationService>();
builder.Services.AddScoped<IEquipmentInspectionValidationService, EquipmentInspectionValidationService>();
builder.Services.AddScoped<IQCHoldValidationService, QCHoldValidationService>();
builder.Services.AddScoped<IAllergenTrackingService, AllergenTrackingService>();

// Authentication configuration
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// HTTP Client for API calls
builder.Services.AddHttpClient("GreenBowlApi", client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"];
    if (!string.IsNullOrEmpty(baseUrl))
    {
        if (!baseUrl.EndsWith('/')) baseUrl += '/';
        client.BaseAddress = new Uri(baseUrl);
    }
    client.Timeout = TimeSpan.FromSeconds(int.Parse(builder.Configuration["ApiSettings:Timeout"] ?? "30"));
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
