using VelocityReport.Application.Interfaces;
using VelocityReport.Application.Services;
using VelocityReport.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Composition root: the only place that knows about all layers
builder.Services.AddSingleton<IBankDepositRepository, InMemoryBankDepositRepository>();
builder.Services.AddScoped<IBankDepositService, BankDepositService>();

var app = builder.Build();

app.MapControllers();

app.Run();
