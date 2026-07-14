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

            await _httpClient.PostAsJsonAsync("/api/notify", payload);
        }
        catch (Exception)
        {
            // Bildirim gönderilemezse sipariş akışını etkilememesi için hata yutuluyor.
        }
    }
}
