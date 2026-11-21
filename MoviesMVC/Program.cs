using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register the application's DbContext dependency injection by sending Db instances 
// to the injected service class constructors' DbContext or Db parameter, using SQLite 
// with the connection string from appsettings.json. 
builder.Services.AddDbContext<DbContext, Db>(
    options => options.UseSqlite(
builder.Configuration.GetConnectionString(nameof(Db))));
builder.Services.AddScoped<IService<GenreRequest, GenreResponse>, GenreService>();
builder.Services.AddScoped<IService<MovieRequest, MovieResponse>, MovieService>();
builder.Services.AddScoped<IService<DirectorRequest, DirectorResponse>, DirectorService>();
// nameof(Db) = "Db" which is the class name.

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Use the en-US culture for every request, independent of the machine's culture, so dates
// (MM/dd/yyyy) and decimals (1,234.50) are always parsed and displayed the same way,
// like the en-US default culture of the Service class.
var cultures = new[] { new System.Globalization.CultureInfo("en-US") };
app.UseRequestLocalization(new Microsoft.AspNetCore.Builder.RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US"),
    SupportedCultures = cultures,
    SupportedUICultures = cultures
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
