using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Infrastructure.Extentions;

public static class ServiceCollectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add infrastructure services here, e.g.:
        // services.AddScoped<IMyService, MyService>();
    }
}
