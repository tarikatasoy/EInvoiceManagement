using EInvoiceManagement.API.BackgroundServices;
using EInvoiceManagement.Business.Services; 
using EInvoiceManagement.Data.Context;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.DataAccess.Concrete;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// db bağlantısı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//redis
var redisConfiguration = "localhost:6379"; 
try 
{
    var multiplexer = ConnectionMultiplexer.Connect(redisConfiguration);
    builder.Services.AddSingleton<IConnectionMultiplexer>(multiplexer);
}
catch(Exception ex)
{
    Console.WriteLine($"[UYARI] Redis bağlantısı kurulamadı: {ex.Message}");
}


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
builder.Services.AddScoped<IUblGeneratorService, UblGeneratorService>(); 

builder.Services.AddHostedService<WorkflowWorkerService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        //db silip tekrar oluşturmak için
        // context.Database.EnsureDeleted();
        // context.Database.EnsureCreated();
        // Console.WriteLine("Veritabanı sıfırlandı ve yeniden oluşturuldu.");

        Console.WriteLine("Veritabanı başlatıldı.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Veritabanı başlatma hatası: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();