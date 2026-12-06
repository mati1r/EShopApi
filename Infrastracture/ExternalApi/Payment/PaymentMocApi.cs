using System.Net.Http;
using System.Text;
using System.Text.Json;
using Core.Enums.Payment.Moc;
using Core.IServices.Infrastructure.ExternalApi.Payment;
using Microsoft.Extensions.Logging;

namespace Infrastracture.ExternalApi.Payment;

public class PaymentMocApi(HttpClient client, ILogger<PaymentMocApi> logger) : IPaymentMocService
{
    private readonly HttpClient _httpClient = client;
    private readonly ILogger<PaymentMocApi> _logger = logger;

    //** Its just a moc service normaly it would also had some sort of encryption but for demonstation purposes I wanted to make it as simple as it is**
    public async Task SendRequest(string email, int paymentId, double value, PaymentMocStatusEnum status)
    {
        using StringContent jsonContent = new(
        JsonSerializer.Serialize(new
        {
            Email = email,
            PaymentId = paymentId,
            Value = value,
            Status = status
        }),
        Encoding.UTF8,
        "application/json");

        try
        {

            using HttpResponseMessage response = await _httpClient.PostAsync(
                "Process",
                jsonContent);

            response.EnsureSuccessStatusCode();

        }
        catch (Exception ex) {
            _logger.Log(LogLevel.Error, ex.Message);
            throw;
        }
    }
}
