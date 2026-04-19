using KsiegaPodatkowa.Application.Contracts;
using KsiegaPodatkowa.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IContractorService, ContractorService>();
        return services;
    }
}
