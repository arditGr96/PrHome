using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.DbInitializer;
using PrHome.Helpers;
using PrHome.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PrHomeDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddIdentity<Users, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<PrHomeDbContext>();

builder.WebHost.UseUrls("http://0.0.0.0:5001");
builder.Services.AddSingleton<IEmailSender, EmailSender>();
builder.Services.AddScoped<IDbInitializer, DbInitializer>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false; // Remove requirement for a digit
    options.Password.RequireLowercase = false; // Remove requirement for a lowercase letter
    options.Password.RequireUppercase = false; // Remove requirement for an uppercase letter
    options.Password.RequireNonAlphanumeric = false; // Remove requirement for a special character
    options.Password.RequiredLength = 6; // Set the minimum password length to your desired value
});

builder.Services.ConfigureApplicationCookie(opcionet =>
{
    opcionet.LoginPath = "/Identity/Account/Login";
    opcionet.LogoutPath = "/Identity/Account/Logout";
    opcionet.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");


SeedDatabase();
app.MapRazorPages();

app.Run();

void SeedDatabase()
{
    using (var scope = app.Services.CreateScope())
    {
        var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        dbInitializer.Initialize();
    }
}