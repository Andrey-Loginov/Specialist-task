using System.Text.Json.Serialization;
using Specialist.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IDiscountCalculator, DiscountCalculator>();
builder.Services.AddScoped<IPrimaryEmailService, FailingPrimaryEmailService>();
builder.Services.AddSingleton<IBackupEmailService, InMemoryBackupEmailService>();

var app = builder.Build();

app.MapControllers();

app.Run();

public partial class Program;
