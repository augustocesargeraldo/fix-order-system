using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi;
using OrderGenerator.Fix;
using OrderGenerator.Requests;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Order Generator API",
        Version = "v1",
        Description = "API for generating and sending orders via FIX protocol",
        Contact = new OpenApiContact
        {
            Name = "Support"
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.EnableAnnotations();
});

builder.Services.AddSingleton<FixSessionManager>();
builder.Services.AddSingleton<IFixSenderService, FixSenderService>();

builder.Services.AddHostedService<FixInitiatorHostedService>();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<OrderRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "Order Generator API v1");
        options.DocumentTitle = "Order Generator - API Documentation";
        options.EnableDeepLinking();
        options.DisplayRequestDuration();
    });
}

app.MapControllers();

app.Run();
