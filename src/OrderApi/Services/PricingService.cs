using OrderApi.Models;

namespace OrderApi.Services;

public interface IPricingService
{
    decimal CalculateTotal(OrderDto dto);
}

public class PricingService : IPricingService
{
    public decimal CalculateTotal(OrderDto dto)
    {
        decimal subtotal = dto.Quantity * dto.UnitPrice;

        // İndirim tutarı hesaplanıyor.
        decimal discountAmount = dto.DiscountRate * 100;

        decimal total = subtotal - discountAmount;
        return total;
    }
}
