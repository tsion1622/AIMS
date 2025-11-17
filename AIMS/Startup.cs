using AIMS.Models;
using AIMS.ViewModels;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using AIMS.Utilities;
using Insya.Localization;

namespace AIMS;
public class Startup
{
    public static class Settings
    {
        public static IConfiguration Configuration;
    }
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        Settings.Configuration = configuration;
    }
    public IConfiguration Configuration { get; }
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRazorPages();
        services.AddScoped<MailService, MailService>();
      
        
        services.AddDistributedMemoryCache();
        services.AddHttpContextAccessor();
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });
        services.AddDbContext<AIMSContext>(options =>
        options.UseSqlServer(Configuration.GetConnectionString("AIMSConnection"))
        );
        services.Configure<MailSettings>(Configuration.GetSection("MailSettings"));
        services.Configure<AppConfig>(Configuration.GetSection("Appconfig"));
        services.AddTransient<IValidateRequest, ValidateRequestConcrete>();
        services.AddTransient<HttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<ExcelImporter, ExcelImporter>();
        services.AddScoped<IExcelExport, ExcelExport>();
        services.AddScoped<StudentManager, StudentManager>();
        services.AddScoped<Localization, Localization>();
        services.AddScoped<UserManagement, UserManagement>();
        services.AddScoped<CurrentUser, CurrentUser>();
        services.AddScoped<Configurations, Configurations>();
        services.AddScoped<DataLevelAuthorization, DataLevelAuthorization>();
        services.AddControllers(config =>
        {
            config.Filters.Add(new AccessFilters());
        });
        services.AddControllersWithViews();
        services.AddDistributedMemoryCache();
        //services.AddHttpClient<DataSyncService>(client =>
        //{
        //    client.BaseAddress = new Uri("http://localhost:91/");
        //    client.DefaultRequestHeaders.Add("X-API-KEY", "tm676fggf56653dse09754f5X");
        //});

        services.AddHangfire(hangfire =>
        {
            hangfire.SetDataCompatibilityLevel(CompatibilityLevel.Version_170);
            hangfire.UseSimpleAssemblyNameTypeSerializer();
            hangfire.UseRecommendedSerializerSettings();
            hangfire.UseColouredConsoleLogProvider();
            hangfire.UseSqlServerStorage(Configuration.GetConnectionString("BGWorker"),
                new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                });

            var server = new BackgroundJobServer(new BackgroundJobServerOptions
            {
                ServerName = "SIMS-Cronjob Server",
            });
        });
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.Use((context, next) =>
            {
                context.Request.Scheme = "https";
                return next();
            });
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseSession();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        });

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();

            endpoints.MapHangfireDashboard("/bgworker");
        });
    }

    public static class Appconfig
    {
        public static void ChangeMenuType(int menuId, string id, string subject, string something, string section, string title)
        {
            // Same logic as before
        }
    }
}