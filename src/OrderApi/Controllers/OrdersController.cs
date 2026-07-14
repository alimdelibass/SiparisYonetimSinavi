using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Models;
using OrderApi.Services;

namespace OrderApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPricingService _pricingService;
    private readonly INotificationClient _notificationClient;

    // Uygulama genelinde son verilen sipariş numarasını tutar.
    private static int _lastOrderNumber = 1000;

    public OrdersController(AppDbContext db, IPricingService pricingService, INotificationClient notificationClient)
    {
        _db = db;
        _pricingService = pricingService;
        _notificationClient = notificationClient;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        var orders = await _db.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create(OrderDto dto)
    {
        var customerName = dto.CustomerName.Trim();

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            CustomerName = customerName,
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            DiscountRate = dto.DiscountRate,
            TotalPrice = _pricingService.CalculateTotal(dto),
            CreatedAt = DateTime.Now
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Sipariş oluşturulunca bildirim mikroservisi tetiklenir.
        _ = _notificationClient.NotifyOrderCreatedAsync(order);

        return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
    }

    private static string GenerateOrderNumber()
    {
        _lastOrderNumber++;
        return $"SPR-{_lastOrderNumber}";
    }
}
