using Microsoft.OpenApi;
using OrderAccumulator.Fix;
using OrderAccumulator.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{   
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Order Accumulator API",
        Version = "v1",
        Description = "Service that accumulates exposures received via FIX",
        Contact = new OpenApiContact { Name = "Support" }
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
builder.Services.AddSingleton<IExposureService, ExposureService>();

builder.Services.AddHostedService<FixAcceptorHostedService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "Order Accumulator API v1");
        options.DocumentTitle = "Order Accumulator - API Documentation";
        options.EnableDeepLinking();
        options.DisplayRequestDuration();
    });
}

app.MapControllers();

app.Run();
