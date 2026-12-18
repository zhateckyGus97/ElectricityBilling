using ElectricityBilling.Repositories;
using ElectricityBilling.Services;
using ElectricityBilling.Websockets;
using Npgsql;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<NpgsqlDataSource>(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("PostgreSql")
        ?? throw new InvalidOperationException("Строка подключения отсутствует");

    return NpgsqlDataSource.Create(connectionString);

});

builder.Services.AddScoped<IBillingRepository, BillingRepository>();
builder.Services.AddSingleton<BillingCalculator>();
builder.Services.AddScoped<BillingService>();
builder.Services.AddScoped<BillingWebSocketHandler>();

var app = builder.Build();

app.UseWebSockets();

app.Map("/ws", (HttpContext context, BillingWebSocketHandler handler) =>
{
    return handler.HandleAsync(context);    
});

#region Для ручной проверки
/*await using (var scope = app.Services.CreateAsyncScope())
{
    var billingService = scope.ServiceProvider
        .GetRequiredService<BillingService>();

    var response = await billingService.CalculateAsync(
        "3e8db17f-29cb-4e22-867f-38a58312456e",
        new DateOnly(2026, 2, 1),
        new DateOnly(2026, 3, 1)
    );

    Console.WriteLine(JsonSerializer.Serialize(response,
        new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }));
}*/
#endregion

app.Run();
