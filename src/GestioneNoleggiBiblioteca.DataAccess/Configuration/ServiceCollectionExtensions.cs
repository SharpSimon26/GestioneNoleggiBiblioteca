using Microsoft.Extensions.DependencyInjection;
using GestioneNoleggiBiblioteca.DataAccess.Database;
using GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;
using GestioneNoleggiBiblioteca.DataAccess.Repositories;
using GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;
using GestioneNoleggiBiblioteca.DataAccess.Services;

namespace GestioneNoleggiBiblioteca.DataAccess.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services)
    {
        // Registrazione dei repository che accedono al database
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        // Repositories
        services.AddScoped<ILibriRepository, LibriRepository>();
        services.AddScoped<ILibriService, LibriService>();

        // Utenti
        services.AddScoped<IUtentiRepository, UtentiRepository>();
        services.AddScoped<IUtentiService, UtentiService>();

        // Noleggio
        services.AddScoped<INoleggioService, NoleggioRepository>();
        services.AddScoped<INoleggioService, NoleggioService>();

        return services;
    }
}