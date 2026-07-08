using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Api.Controllers;
using OrderManagement.Api.Data;
using OrderManagement.Api.Dtos;
using OrderManagement.Api.Models;

namespace OrderManagement.Tests;

public class ControllerTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateClient_ShouldCreateClient()
    {
        // Arrange
        await using var context = CreateContext();
        var controller = new ClientsController(context);

        var dto = new CreateClientDto
        {
            FirstName = "Анатолий",
            LastName = "Селеонов",
            BirthDate = new DateTime(2004, 5, 15)
        };

        // Act
        var result = await controller.CreateClient(dto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();

        var client = createdResult!.Value as Client;
        client.Should().NotBeNull();
        client!.Id.Should().BeGreaterThan(0);
        client.FirstName.Should().Be("Анатолий");
        client.LastName.Should().Be("Селеонов");
    }

    [Fact]
    public async Task GetClient_ShouldReturnClient_WhenClientExists()
    {
        // Arrange
        await using var context = CreateContext();

        var client = new Client
        {
            FirstName = "Иван",
            LastName = "Иванов",
            BirthDate = new DateTime(2000, 1, 1)
        };

        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var controller = new ClientsController(context);

        // Act
        var result = await controller.GetClient(client.Id);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();

        var returnedClient = okResult!.Value as Client;
        returnedClient.Should().NotBeNull();
        returnedClient!.Id.Should().Be(client.Id);
    }

    [Fact]
    public async Task CreateOrder_ShouldCreateOrder_WhenClientExists()
    {
        // Arrange
        await using var context = CreateContext();

        var client = new Client
        {
            FirstName = "Петр",
            LastName = "Петров",
            BirthDate = new DateTime(2001, 2, 2)
        };

        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var controller = new OrdersController(context);

        var dto = new CreateOrderDto
        {
            Amount = 2500,
            OrderDateTime = new DateTime(2026, 7, 8, 14, 0, 0),
            Status = OrderStatus.Completed,
            ClientId = client.Id
        };

        // Act
        var result = await controller.CreateOrder(dto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();

        var order = createdResult!.Value as Order;
        order.Should().NotBeNull();
        order!.Amount.Should().Be(2500);
        order.ClientId.Should().Be(client.Id);
        order.Status.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public async Task GetOrders_ShouldFilterByStatus()
    {
        // Arrange
        await using var context = CreateContext();

        var client = new Client
        {
            FirstName = "Сергей",
            LastName = "Сергеев",
            BirthDate = new DateTime(1999, 3, 3)
        };

        context.Clients.Add(client);
        await context.SaveChangesAsync();

        context.Orders.AddRange(
            new Order
            {
                Amount = 1000,
                OrderDateTime = DateTime.UtcNow,
                Status = OrderStatus.Completed,
                ClientId = client.Id
            },
            new Order
            {
                Amount = 2000,
                OrderDateTime = DateTime.UtcNow,
                Status = OrderStatus.Cancelled,
                ClientId = client.Id
            }
        );

        await context.SaveChangesAsync();

        var controller = new OrdersController(context);

        // Act
        var result = await controller.GetOrders(
            clientId: null,
            status: OrderStatus.Completed,
            minAmount: null,
            maxAmount: null
        );

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();

        var orders = okResult!.Value as List<Order>;

        orders.Should().NotBeNull();

        var filteredOrder = orders!.Single();

        filteredOrder.Status.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public async Task DeleteOrder_ShouldRemoveOrder()
    {
        // Arrange
        await using var context = CreateContext();

        var client = new Client
        {
            FirstName = "Алексей",
            LastName = "Алексеев",
            BirthDate = new DateTime(1998, 4, 4)
        };

        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var order = new Order
        {
            Amount = 3000,
            OrderDateTime = DateTime.UtcNow,
            Status = OrderStatus.NotProcessed,
            ClientId = client.Id
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var controller = new OrdersController(context);

        // Act
        var result = await controller.DeleteOrder(order.Id);

        // Assert
        result.Should().BeOfType<NoContentResult>();

        var deletedOrder = await context.Orders.FindAsync(order.Id);
        deletedOrder.Should().BeNull();
    }
}