using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using Azure.Data.Tables;
using ABCRetailWebApp.Services;
using ABCRetail.Web.Services;

// This entry point is needed for the async Main method
public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorPages(); // Add this
        builder.Services.AddControllersWithViews();
        builder.Services.AddControllers();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IContractService, ContractService>();

        // Get the connection string
        var connectionString = builder.Configuration.GetConnectionString("AzureStorage")
            ?? builder.Configuration["AzureStorage:ConnectionString"];

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Azure Storage connection string is not configured.");
        }

        // Azure Storage configuration
        builder.Services.AddSingleton<BlobServiceClient>(provider =>
            new BlobServiceClient(connectionString));
        builder.Services.AddSingleton<QueueServiceClient>(provider =>
            new QueueServiceClient(connectionString));
        builder.Services.AddSingleton<ShareServiceClient>(provider =>
            new ShareServiceClient(connectionString));
        builder.Services.AddSingleton<TableServiceClient>(provider =>
            new TableServiceClient(connectionString));

        // Register your AzureStorageService
        builder.Services.AddSingleton<AzureStorageService>();

        var app = builder.Build();

        // Initialize table storage on startup
        using (var scope = app.Services.CreateScope())
        {
            var storageService = scope.ServiceProvider.GetRequiredService<AzureStorageService>();
            try
            {
                await storageService.InitializeAllAsync();
                Console.WriteLine("Azure storage initialized successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing Azure storage: {ex.Message}");
            }
        }

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();


        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        await app.RunAsync();
    }
}