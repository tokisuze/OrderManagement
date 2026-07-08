namespace OrderManagement.Api.Models;

public class BirthdayCompletedOrderReport
{
    public int ClientId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }
}