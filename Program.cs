using Azure.Storage.Blobs;
using Project_CLDV6212_POE.Views.Blob;
using Project_CLDV6212_POE.Views.Queue;
using Project_CLDV6212_POE.Views.File;

namespace Project_CLDV6212_POE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // ADDED THE BLOB code BELOW
            var blobServiceClient = new BlobServiceClient
            (builder.Configuration.GetConnectionString("AzureBlobStorage"));
            builder.Services.AddSingleton(blobServiceClient);
            builder.Services.AddScoped<AzureBlobService>();

            // the Table code here (NO code?);

            //Queue code here:
            var connectionString = builder.Configuration.GetConnectionString
                ("AzureQueueConnectionString");
            var queueName = builder.Configuration["AzureQueueSettings:QueueName"];

            builder.Services.AddSingleton(new AzureQueueService(connectionString, queueName));


            //File code here;
            string storageAccountName = builder.Configuration["AzureFileStorage:AccountName"];
            string fileShareName = builder.Configuration["AzureFileStorage:FileShareName"];
            string storageAccountKey = builder.Configuration["AzureFileStorage:AccountKey"];

            builder.Services.AddSingleton(new AzureFileService(storageAccountName, fileShareName, storageAccountKey));

            builder.Services.AddControllersWithViews();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}