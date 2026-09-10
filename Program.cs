using Project_CLDV6212_POE.Views.Blob;
using Project_CLDV6212_POE.Views.File;
using Project_CLDV6212_POE.Views.Queue;
namespace Project_CLDV6212_POE;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();
        builder.Services.AddControllersWithViews(options => options.Filters.Add<StorageErrorFilter>());
        builder.Services.AddScoped<AzureBlobService>();
        builder.Services.AddScoped<AzureFileService>();
        builder.Services.AddScoped<AzureQueueService>();
        var app = builder.Build();
        if (!app.Environment.IsDevelopment()) app.UseHsts();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();
        app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
        app.Run();
    }
}
