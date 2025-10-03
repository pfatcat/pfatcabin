using OffGridCabin.Services;
using OffGridCabin.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure application configuration from appconfig.json
builder.Configuration.AddJsonFile("appconfig.json", optional: false, reloadOnChange: true);

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add controllers for API proxy
builder.Services.AddControllers();

// Register HttpClient
builder.Services.AddHttpClient();

// Register configuration
builder.Services.Configure<AppConfig>(builder.Configuration);

// Register application services
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<SolarService>();
builder.Services.AddScoped<DataCacheService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Map controllers for API proxy
app.MapControllers();

// Map Blazor Hub
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();