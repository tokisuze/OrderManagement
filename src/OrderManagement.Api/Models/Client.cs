using System.Text.Json.Serialization;

namespace OrderManagement.Api.Models;

public class Client
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    [JsonIgnore]
    public List<Order> Orders { get; set; } = new();
}