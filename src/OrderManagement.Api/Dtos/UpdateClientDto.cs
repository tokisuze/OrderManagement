namespace OrderManagement.Api.Dtos;

public class UpdateClientDto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }
}