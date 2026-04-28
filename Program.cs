using SyncfusionGantt.Areas.SyncfusionGantt.Interfaces;
using SyncfusionGantt.Areas.SyncfusionGantt.Services;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);

var syncfusionLicense = builder.Configuration["SyncfusionLicense"];
if (!string.IsNullOrEmpty(syncfusionLicense))
{
    SyncfusionLicenseProvider.RegisterLicense(syncfusionLicense);
}


builder.Services.AddControllersWithViews();

// Decouples business logic from controller for better testability and maintenance
builder.Services.AddScoped<ISyncfusionGanttService, SyncfusionGanttService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Required to serve client-side assets like CSS and JS

app.UseRouting();
app.UseAuthorization();

// Directs traffic to the primary Gantt view as the application entry point
app.MapGet("/", () => Results.Redirect("/SyncfusionGantt/SyncfusionGantt/Index"));

// Isolates Gantt-specific routing to prevent conflicts with other modules
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=SyncfusionGantt}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
