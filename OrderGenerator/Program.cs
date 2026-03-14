using FluentValidation;
using FluentValidation.AspNetCore;
using OrderGenerator.Fix;
using OrderGenerator.Models;
using OrderGenerator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<FixSessionManager>();
builder.Services.AddSingleton<IFixClientService, FixClientService>();

builder.Services.AddHostedService<FixInitiatorHostedService>();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<OrderRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
