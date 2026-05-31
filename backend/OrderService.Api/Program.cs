var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<OrderPricingService>();

var app = builder.Build();

app.MapControllers();
app.Run();
