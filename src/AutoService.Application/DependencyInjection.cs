using System;
using System.Collections.Generic;
using System.Text;
using AutoService.Application.Cars;
using AutoService.Application.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ICarService, CarService>();
        return services;
    }
}
