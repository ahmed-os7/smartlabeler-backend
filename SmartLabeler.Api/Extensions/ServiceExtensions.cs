using System.Reflection;
using FluentValidation;
using FluentValidation.AspNetCore;
using SmartLabeler.Shared.DTOs.Auth;

namespace SmartLabeler.Api.Extensions;

public static class ServiceExtensions
{
    public static void AddApiLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(RegisterDto).Assembly);
    }
}
