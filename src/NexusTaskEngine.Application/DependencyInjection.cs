using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NexusTaskEngine.Application.Services;
using NexusTaskEngine.Application.Validators;

namespace NexusTaskEngine.Application;

/// <summary>
/// Extensões para configurar os serviços da camada Application no container de DI.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços de aplicação e validadores FluentValidation.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <returns>O builder de serviços para encadeamento.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registra os serviços de negócio
        services.AddScoped<CategoriaService>();
        services.AddScoped<ProdutoService>();
        services.AddScoped<ClienteService>();
        services.AddScoped<PedidoService>();

        // Registra os validadores FluentValidation
        services.AddValidatorsFromAssemblyContaining<CategoriaCreateValidator>();

        return services;
    }
}
