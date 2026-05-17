using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using SmartLabeler.Infrastructure.Persistence.DbContexts;
using SmartLabeler.Infrastructure.Persistence.Repositories;
using SmartLabeler.Core.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Core.Service.Implementations;
using SmartLabeler.Shared.Helpers.JwtHelper;

using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Shared.DTOs.Auth;
using SmartLabeler.Shared.DTOs.Models;

namespace SmartLabeler.Infrastructure.Presentation.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        
        services.AddScoped<JwtHelper>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IImageRepository, ImageRepository>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<ILabelRepository, LabelRepository>();
        services.AddScoped<ILabelingService, LabelingService>();

        // Email Configuration
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddScoped<IEmailService, EmailService>();
        
        // AI Model Management
        services.Configure<AiModelSettings>(configuration.GetSection(AiModelSettings.SectionName));
        services.AddScoped<IPredictionHistoryRepository, PredictionHistoryRepository>();
        services.AddScoped<IModelService, ModelService>();

        // AI integration service (typed HttpClient backed by IHttpClientFactory)
        services.AddHttpClient<IAiModelService, AiModelService>((sp, client) =>
        {
            var aiSettings = sp.GetRequiredService<IOptions<AiModelSettings>>().Value;
            client.BaseAddress = new Uri(aiSettings.BaseUrl.TrimEnd('/') + "/");
            client.Timeout     = TimeSpan.FromSeconds(aiSettings.TimeoutSeconds);
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        });

        // System and Settings
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ISystemService, SystemService>();

        services.AddMemoryCache();
        services.AddHttpContextAccessor();
        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        return services;
    }

    public static IServiceCollection AddInfrastructurePresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            o.RequireHttpsMetadata = false;
            o.SaveToken = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                ValidIssuer = configuration["JwtSettings:Issuer"],
                ValidAudience = configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"] ?? "super_secret_key_1234567890123456"))
            };
        });

        return services;
    }
}
