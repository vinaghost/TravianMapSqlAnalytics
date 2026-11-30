using System.Data.Common;

using Features.Shared.Behaviors;
using Features.Shared.Services;

using FluentValidation;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using MySqlConnector;

using Serilog;

[assembly: Behaviors(
    typeof(QueryCachingBehavior<,>)
)]

namespace Features
{
    public enum DatabaseConnectionType
    {
        Villages,
        Servers
    }

    public static class AppMixins
    {
        public static void ConfigureFeatures(this IHostApplicationBuilder builder)
        {
            builder.ConfigureServices();
            builder.ConfigureLogging();
            builder.ConfigureDbConnection();
        }

        private static void ConfigureServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<CacheService>();
            var assembly = typeof(AppMixins).Assembly;
            builder.Services.AddValidatorsFromAssembly(assembly);

            builder.Services.AddFeaturesHandlers();
        }

        public static void ConfigureLogging(this IHostApplicationBuilder builder)
        {
            builder.Services.AddSerilog(c => c
                    .ReadFrom.Configuration(builder.Configuration));
        }

        private static void ConfigureDbConnection(this IHostApplicationBuilder builder)
        {
            builder.Services.AddScoped<ServerCache>();

            builder.Services.AddSingleton(serviceProvider =>
            {
                var dataSourceBuilder = new MySqlDataSourceBuilder($"{builder.Configuration["DatabaseConnectionString"]!}Allow User Variables=true")
                            .UseLoggerFactory(serviceProvider.GetService<ILoggerFactory>());
                return dataSourceBuilder.Build();
            });

            builder.Services.AddKeyedScoped<DbConnection>(DatabaseConnectionType.Villages, (serviceProvider, serviceKey) =>
            {
                var serverCache = serviceProvider.GetRequiredService<ServerCache>();
                if (serverCache.Server is null)
                {
                    throw new InvalidOperationException("Server cache is not initialized.");
                }
                var dataSource = serviceProvider.GetRequiredService<MySqlDataSource>();
                var connection = dataSource.CreateConnection();
                connection.Open();
                connection.ChangeDatabase(serverCache.Server);
                return connection;
            });

            builder.Services.AddKeyedScoped<DbConnection>(DatabaseConnectionType.Servers, (serviceProvider, serviceKey) =>
            {
                var dataSource = serviceProvider.GetRequiredService<MySqlDataSource>();
                var connection = dataSource.CreateConnection();
                connection.Open();
                connection.ChangeDatabase("Servers");
                return connection;
            });
        }
    }
}