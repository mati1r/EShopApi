using Core.IServices.Infrastructure.ExternalApi.Payment;
using Infrastracture.ExternalApi.Payment;

namespace Application.ProgramConfiguration;

public static class HttpClients
{
    public static IServiceCollection AddHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IPaymentMocService, PaymentMocApi>(client =>
        {
            client.BaseAddress = new Uri(configuration["PaymentMoc:BaseUrl"]!);
        });

        return services;
    }
}
