using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.BusinessLogic.Services;
using FUNewsManagementSystem.DataAccess;
using FUNewsManagementSystem.DataAccess.Repositories;
using FUNewsManagementSystem.DataAccess.Repositories.Implementations;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.DataProtection;
using System.IO;
using FUNewsManagementSystem.Presentation.Hubs; // ✅ Thêm namespace cho NotificationHub
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// 🧩 TẮT BrowserLink và Hot Reload để tránh lỗi 400 / script injection
// =====================================================================
Environment.SetEnvironmentVariable("ASPNETCORE_HOSTINGSTARTUPASSEMBLIES", "");
Environment.SetEnvironmentVariable("DOTNET_WATCH", "0");

// =====================================================================
// 🧩 LOGGING
// =====================================================================
builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Debug);
});

// =====================================================================
// 🧩 SESSION + DATAPROTECTION (chống lỗi cookie/session 400)
// =====================================================================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".FUNews.Session.v4"; // ép cookie mới
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ Lưu key vào thư mục nội bộ (ổn định khi debug)
var keyFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "Keys");
Directory.CreateDirectory(keyFolder);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keyFolder))
    .SetApplicationName("FUNewsManagementSystem")
    .SetDefaultKeyLifetime(TimeSpan.FromDays(90));

// =====================================================================
// 🧩 RAZOR PAGES CONFIG (bắt buộc AddNewtonsoftJson để AJAX JSON hoạt động)
// =====================================================================
builder.Services.AddRazorPages()
    .AddRazorRuntimeCompilation()
    .AddNewtonsoftJson();

// =====================================================================
// 🧩 DATABASE CONTEXT
// =====================================================================
builder.Services.AddDbContext<FUNewsManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =====================================================================
// 🧩 DEPENDENCY INJECTION
// =====================================================================
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<INewsTagRepository, NewsTagRepository>();
builder.Services.AddScoped<INewsTagService, NewsTagService>();
builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ICommentService, CommentService>();

// =====================================================================
// 🧩 SIGNALR CONFIGURATION (⚠️ phải đặt TRƯỚC khi Build app)
// =====================================================================
builder.Services.AddSignalR();

// =====================================================================
// 🧩 BUILD APP
// =====================================================================
var app = builder.Build();

// =====================================================================
// 🧩 MIDDLEWARE DEBUG - log lỗi thật trong Console
// =====================================================================
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"🔥 Middleware caught: {ex}");
        throw;
    }
});

// =====================================================================
// 🧩 EXCEPTION HANDLING
// =====================================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// =====================================================================
// 🧩 STATIC FILES, SESSION, ROUTING
// =====================================================================
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// =====================================================================
// 🧩 MAP RAZOR PAGES + SIGNALR HUB
// =====================================================================
app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationHub"); // ✅ Đường dẫn kết nối SignalR
app.MapHub<CommentHub>("/commentHub");


// =====================================================================
// 🧩 AUTO-CREATE DEFAULT ADMIN (chạy 1 lần khi start)
// =====================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var accountService = services.GetRequiredService<ISystemAccountService>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    var adminEmail = "admin@FUNewsManagementSystem.org";
    var adminPassword = "@@abc123@@";

    try
    {
        var admin = await accountService.GetByEmailAsync(adminEmail);
        if (admin == null)
        {
            await accountService.AddAsync(new FUNewsManagementSystem.DataAccess.Entities.SystemAccount
            {
                AccountName = "Admin",
                AccountEmail = adminEmail,
                AccountPassword = adminPassword,
                AccountRole = 0
            });
            logger.LogInformation("✅ Default admin created: {AdminEmail}", adminEmail);
        }
        else
        {
            logger.LogInformation("ℹ️ Admin account already exists: {AdminEmail}", adminEmail);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Error creating default admin.");
    }
}

// =====================================================================
// 🧩 RUN APP
// =====================================================================
app.Run();
