using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NexusTaskEngine.Infrastructure.Data;

namespace NexusTaskEngine.Infrastructure;

/// <summary>
/// Extensões para configurar os serviços de infraestrutura no container de injeção de dependência.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços de infraestrutura ao container.
    /// Configura o DbContext com PostgreSQL.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <param name="configuration">Configuração da aplicação.</param>
    /// <returns>O builder de serviços para encadeamento.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=nexus_semijoias;Username=postgres;Password=postgres";

        services.AddDbContext<LojaDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.EnableSensitiveDataLogging(false); // Desabilitar em produção
        });

        return services;
    }
}
