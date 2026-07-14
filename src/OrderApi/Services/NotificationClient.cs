using System.Net.Http.Json;
using OrderApi.Models;

namespace OrderApi.Services;

public interface INotificationClient
{
    Task NotifyOrderCreatedAsync(Order order);
}

public class NotificationClient : INotificationClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NotificationClient> _logger;

    public NotificationClient(HttpClient httpClient, ILogger<NotificationClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task NotifyOrderCreatedAsync(Order order)
    {
        try
        {
            var payload = new
            {
                order.OrderNumber,
                order.CustomerName,
                order.TotalPrice
            };

            var response = await _httpClient.PostAsJsonAsync("/api/notify", payload);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Bildirim servisi başarısız döndü. StatusCode={StatusCode}, OrderNumber={OrderNumber}",
                    response.StatusCode,
                    order.OrderNumber);
            }
        }
        catch (Exception ex)
        {
            // Sipariş akışını bozmamak için yutulur; kök neden logsuz kalmasın diye kaydedilir.
            _logger.LogError(ex, "Bildirim gönderilemedi. OrderNumber={OrderNumber}", order.OrderNumber);
        }
    }
}
