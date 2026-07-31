using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServicioPedidos.Application.Interfaces;
using ServicioPedidos.Infrastructure.Persistence;
using ServicioPedidos.Infrastructure.Services;

namespace ServicioPedidos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PedidosDatabase")
            ?? throw new InvalidOperationException("Connection string 'PedidosDatabase' was not found.");

        services.AddDbContext<PedidosDbContext>(options => options.UseSqlServer(
            connectionString,
            sqlOptions => sqlOptions.EnableRetryOnFailure()));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<PedidosDbContext>());
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        var customerServiceBaseUrl = configuration["CustomerService:BaseUrl"]
            ?? throw new InvalidOperationException("Customer service base URL was not configured.");
        var timeoutValue = configuration["CustomerService:TimeoutSeconds"];
        var customerServiceTimeoutSeconds = int.TryParse(timeoutValue, out var parsedTimeoutSeconds)
            ? parsedTimeoutSeconds
            : 5;

        services.AddHttpClient<ICustomerClient, JsonPlaceholderCustomerClient>(client =>
        {
            client.BaseAddress = new Uri(customerServiceBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(customerServiceTimeoutSeconds);
        });
        services.AddScoped<IAuditLogger, LoggerAuditLogger>();

        return services;
    }
}
