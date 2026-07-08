using OrderManagement.Api.Models;

namespace OrderManagement.Api.Dtos;

public class CreateOrderDto
{
    public decimal Amount { get; set; }

    public DateTime OrderDateTime { get; set; }

    public OrderStatus Status { get; set; }

    public int ClientId { get; set; }
}