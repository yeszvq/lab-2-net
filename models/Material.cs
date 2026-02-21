namespace WarehouseApp.Models;

public class Material
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "шт";     // шт, кг, м³ и т.д.
    public decimal MinStock { get; set; }        // минимальный остаток

   
    public Category? Category { get; set; }
}