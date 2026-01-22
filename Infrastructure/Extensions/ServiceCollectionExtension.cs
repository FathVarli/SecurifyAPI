using Infrastructure.Configurations.AppSettings;
using Infrastructure.Configurations.Mapper;
using Infrastructure.Configurations.Mapper.Mapster;
using Infrastructure.Configurations.Mapper.Mapster.Configuration;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var appSettings = new AppSettings();
        configuration.Bind(appSettings);
        services.AddSingleton(appSettings);
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(appSettings.PostgresqlSettings.ConnectionString);
        });
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IMapperAdapter, MapsterAdapter>();
        MapsterConfig.Configure();
    }
}