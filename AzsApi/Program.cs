using AzsApi.Data;
using AzsApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AzsContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Сервисы: вся работа с базой данных находится в них
builder.Services.AddScoped<IFirmyService, FirmyService>();
builder.Services.AddScoped<IAzsService, AzsService>();
builder.Services.AddScoped<IToplivoService, ToplivoService>();
builder.Services.AddScoped<IFirmyToplivoService, FirmyToplivoService>();
builder.Services.AddScoped<IKlientyService, KlientyService>();
builder.Services.AddScoped<IProdazhiService, ProdazhiService>();
builder.Services.AddHttpClient<IClientService, ClientService>()
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        // Доверяем локальному dev-сертификату только при обращении к localhost
        ServerCertificateCustomValidationCallback = (request, _, _, errors) =>
            errors == System.Net.Security.SslPolicyErrors.None ||
            request.RequestUri?.Host is "localhost" or "127.0.0.1"
    });

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
