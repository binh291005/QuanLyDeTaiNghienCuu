using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Nhom4_QLDeTaiNCKH.Data;
using Nhom4_QLDeTaiNCKH.Filters;
using Nhom4_QLDeTaiNCKH.Services;

namespace Nhom4_QLDeTaiNCKH;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connection = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");
        builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connection));
        builder.Services.AddControllersWithViews(options => options.Filters.Add<BusinessConflictFilter>());
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddScoped<HoSoSinhVienService>();
        builder.Services.AddScoped<ResearchChatService>();
        builder.Services.AddMemoryCache();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });
        builder.Services.AddHttpClient<AiAssistantClient>(client =>
        {
            var baseUrl = builder.Configuration["AiService:BaseUrl"]
                          ?? "http://127.0.0.1:8000/";

            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(Math.Clamp(builder.Configuration.GetValue("AiService:TimeoutSeconds", 90), 5, 180));
        });
        var app = builder.Build();
        var sqlOptions = new SqlConnectionStringBuilder(connection);
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            try
            {
                if (builder.Configuration.GetValue("Database:AutoMigrate", true)) db.Database.Migrate();
                if (builder.Configuration.GetValue("Database:SeedDemoData", true)) DemoData.Seed(db);
            }
            catch (SqlException ex) when (sqlOptions.DataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase))
            {
                var instance = sqlOptions.DataSource.Split('\\').LastOrDefault() ?? "MSSQLLocalDB";
                throw new InvalidOperationException(
                    $"Không kết nối được SQL Server LocalDB instance '{instance}' (database '{sqlOptions.InitialCatalog}'). " +
                    $"Kiểm tra bằng lệnh `SqlLocalDB info {instance}` và khởi động bằng `SqlLocalDB start {instance}`. " +
                    $"Nếu LocalDB báo lỗi tạo automatic instance hoặc lỗi API, hãy Repair/cài lại SQL Server Express LocalDB trong Visual Studio Installer. Chi tiết: {ex.Message}", ex);
            }
        }
        if (builder.Configuration.GetValue("initialize-only", false)) return;
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
            app.UseHttpsRedirection();
        }
        app.UseRouting();
        app.UseSession();
        app.UseAuthorization();
        app.MapStaticAssets();
        app.MapControllerRoute("default", "{controller=DeTai}/{action=Index}/{id?}").WithStaticAssets();
        app.Run();
    }
}
