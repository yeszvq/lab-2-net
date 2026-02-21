namespace WarehouseApp.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ContactPerson { get; set; }
    public string? Address { get; set; }

    public List<Movements> Movements { get; set; } = new();  // связь 1:N
}