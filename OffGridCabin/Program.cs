using OffGridCabin.Services;
using OffGridCabin.Models;

var builder = WebApplication.CreateBuilder(args);

// Cloud Run sets PORT; listen on 0.0.0.0 so the container accepts external traffic. In Development, use localhost so the log shows http://localhost:8080.
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
var url = builder.Environment.IsDevelopment() ? $"http://localhost:{port}" : $"http://0.0.0.0:{port}";
builder.WebHost.UseUrls(url);

// Configure: appconfig.json first (base/placeholders), then env vars so Cloud Run vars override
builder.Configuration.AddJsonFile("appconfig.json", optional: false, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add controllers for API proxy
builder.Services.AddControllers();

// Register HttpClient: typed clients so Solar and Weather do not share headers
builder.Services.AddHttpClient<SolarService>();
builder.Services.AddHttpClient<WeatherService>();

// Register configuration
builder.Services.Configure<AppConfig>(builder.Configuration);

// Register application services
builder.Services.AddScoped<DataCacheService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Map controllers for API proxy
app.MapControllers();

// Map Blazor Hub
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();