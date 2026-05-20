using Microsoft.OpenApi.Models;
using Serilog;
using SmartLabeler.Api.Extensions;
using SmartLabeler.Infrastructure.Presentation.DependencyInjection;
using SmartLabeler.Infrastructure.Presentation.Middlewares;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

#region Serilog

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

#endregion

#region Services

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
                origin == "http://localhost:5173" ||
                origin == "http://127.0.0.1:5173" ||
                origin == "https://smartlabeler.vercel.app" ||
                origin.EndsWith(".vercel.app")
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartLabeler API",
        Version = "v1",
        Description = "AI Powered Active Learning Image Labeling System"
    });

    // JWT Authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // XML Comments
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Infrastructure Layers
builder.Services.AddInfrastructurePersistence(builder.Configuration);
builder.Services.AddInfrastructurePresentation(builder.Configuration);
builder.Services.AddApiLayer();

#endregion

var app = builder.Build();

#region Middleware

// Global Exception Middleware
app.UseMiddleware<ExceptionMiddleware>();

// Swagger يعمل في Production و Development
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartLabeler API v1");
    options.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowFrontend");


app.UseAuthentication();

app.UseAuthorization();

#endregion

#region Endpoints

app.MapControllers();

app.MapHealthChecks("/health");

#endregion

try
{
    Log.Information("Starting SmartLabeler API");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
}
finally
{
    Log.CloseAndFlush();
}  