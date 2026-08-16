using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using Serilog;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Services;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Data;
using ServiceFlow.Data.Identity;
using ServiceFlow.Data.UnitOfWork;
using ServiceFlow.Web.BackgroundServices;
using ServiceFlow.Web.Identity;
using ServiceFlow.Web.Middleware;
using ServiceFlow.Web.Seed;
using ServiceFlow.Web.Services;
using ServiceFlow.Web.Settings;
using Microsoft.AspNetCore.Identity.UI.Services;
// Create the application builder.
var builder = WebApplication.CreateBuilder(args);

// Configure Serilog.
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/serviceflow-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14)
    .CreateLogger();

// Replace the default ASP.NET Core logger with Serilog.
builder.Host.UseSerilog();

try
{
    // Read the database connection string.
    string connectionString =
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Connection string 'DefaultConnection' was not found.");

    // Database services.
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    // Identity configuration.
    builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;

        // Password rules
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;

        // User rules
        options.User.RequireUniqueEmail = true;

        // Lockout rules
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(10);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager<ApplicationSignInManager>();

    // MVC and Razor Pages.
    builder.Services.AddControllersWithViews();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "ServiceFlow API",
            Version = "v1",
            Description =
                "REST API for managing customers, products, categories, and service jobs."
        });
    });
    // Application services.
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<IProductService, ProductService>();
    builder.Services.AddScoped<IServiceJobService, ServiceJobService>();
    builder.Services.AddHostedService<OverdueJobBackgroundService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IReportService, ReportService>();
    // Email settings + service.
    builder.Services.Configure<EmailSettings>(
        builder.Configuration.GetSection(
            "EmailSettings"));

    builder.Services.AddScoped<
        IEmailService,
        EmailService>();
    builder.Services.AddScoped<
    IEmailSender,
    IdentityEmailSender>();
    builder.Services.AddScoped<
    IServiceJobNotificationService,
    ServiceJobNotificationService>();
   
  

    QuestPDF.Settings.License = LicenseType.Community;
    var app = builder.Build();

    // Global exception handling middleware.
    app.UseMiddleware<GlobalExceptionMiddleware>();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();

        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(
                "/swagger/v1/swagger.json",
                "ServiceFlow API v1");
        });
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    // Authentication must be before authorization.
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.MapRazorPages();

    // Create the roles and default administrator.
    await DbSeeder.SeedAsync(app.Services);

    Log.Information("ServiceFlow application started.");

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(
        exception,
        "ServiceFlow terminated unexpectedly.");
}
finally
{
    await Log.CloseAndFlushAsync();
}