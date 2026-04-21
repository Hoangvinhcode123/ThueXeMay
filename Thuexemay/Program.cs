using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Thuexemay;
using Thuexemay.Data;
using Thuexemay.Services;

var builder = WebApplication.CreateBuilder(args);

// ==================== SERVICES CONFIGURATION ====================

// Data Protection (Persist keys for Docker stability)
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "keys")))
    .SetApplicationName("MotoRent");

// MVC + Razor
builder.Services.AddControllersWithViews();

// DbContext with SQL Server + Retry on failure
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("Using connection string: {Server}",
        connectionString?.Split(';').FirstOrDefault(s => s.Contains("Server=")) ?? "Not found");

    options.UseSqlServer(connectionString, sqlOptions =>
    {
        // Enable retry on failure for resilience
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 10,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);

        // Connection timeout
        sqlOptions.CommandTimeout(60);
    });

    // Ignore pending model changes warning (useful for production/docker startup)
    options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
});

// Cookie Authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
    options.AddPolicy("UserOrAdmin", policy =>
        policy.RequireRole("User", "Admin"));
});

// Session (for backward compatibility during migration)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Custom Services
builder.Services.AddScoped<IXeService, XeService>();
builder.Services.AddScoped<IDonDatXeService, DonDatXeService>();

// ==================== APP CONFIGURATION ====================

var app = builder.Build();

// Seed Database with retry logic
var logger = app.Services.GetRequiredService<ILogger<Program>>();
var maxRetries = 30;
var retryDelay = TimeSpan.FromSeconds(2);
var dbConnected = false;

for (int i = 0; i < maxRetries && !dbConnected; i++)
{
    using var scope = app.Services.CreateScope();
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Apply migrations
        logger.LogInformation("Applying migrations...");
        context.Database.Migrate();

        logger.LogInformation("✅ Database connected successfully");

        // Seed data
        SeedData.Initialize(context);
        logger.LogInformation("✅ Database seeded successfully");

        dbConnected = true;
    }
    catch (Exception ex)
    {
        logger.LogWarning("⏳ Database connection failed (attempt {Attempt}/{MaxRetries}): {Message}",
            i + 1, maxRetries, ex.Message);
    }

    if (!dbConnected && i < maxRetries - 1)
    {
        Thread.Sleep(retryDelay);
    }
}

if (!dbConnected)
{
    logger.LogError("❌ Failed to connect to database after {MaxRetries} attempts", maxRetries);
    // Continue anyway - app might recover later
}

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Middleware order matters
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Xe}/{action=TrangChu}/{id?}");

app.Run();
