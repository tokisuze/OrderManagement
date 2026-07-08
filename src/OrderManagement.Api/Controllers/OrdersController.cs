using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Api.Data;
using OrderManagement.Api.Dtos;
using OrderManagement.Api.Models;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders(
        int? clientId,
        OrderStatus? status,
        decimal? minAmount,
        decimal? maxAmount,
        int page = 1,
        int pageSize = 10)
    {
        var query = _context.Orders.AsQueryable();

        if (clientId.HasValue)
        {
            query = query.Where(x => x.ClientId == clientId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (minAmount.HasValue)
        {
            query = query.Where(x => x.Amount >= minAmount.Value);
        }

        if (maxAmount.HasValue)
        {
            query = query.Where(x => x.Amount <= maxAmount.Value);
        }

        var orders = await query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto dto)
    {
        var clientExists = await _context.Clients.AnyAsync(x => x.Id == dto.ClientId);

        if (!clientExists)
        {
            return BadRequest("Client with specified Id was not found.");
        }

        var order = new Order
        {
            Amount = dto.Amount,
            OrderDateTime = dto.OrderDateTime,
            Status = dto.Status,
            ClientId = dto.ClientId
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, UpdateOrderDto dto)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        var clientExists = await _context.Clients.AnyAsync(x => x.Id == dto.ClientId);

        if (!clientExists)
        {
            return BadRequest("Client with specified Id was not found.");
        }

        order.Amount = dto.Amount;
        order.OrderDateTime = dto.OrderDateTime;
        order.Status = dto.Status;
        order.ClientId = dto.ClientId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}