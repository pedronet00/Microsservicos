using Microsoft.Extensions.DependencyInjection;
using Produtos.Application.Interfaces;
using Produtos.Application.Services;
using Produtos.Domain.Interfaces;
using Produtos.Infrastructure.Repositories;
using Produtos.Infrastructure.UnitOfWork;

namespace Produto.Crosscutting;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IProdutoRepository, ProdutoRepository>();

        // Services
        services.AddScoped<IProdutoService, ProdutoService>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        return services;
    }
}
