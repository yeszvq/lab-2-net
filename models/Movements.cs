namespace WarehouseApp.Models;

public class Movements
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public int WarehouseId { get; set; }
    public int? SupplierId { get; set; } 
    public decimal Quantity { get; set; }    // >0 приход, <0 расход
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
    //public string? DocumentNumber { get; set; }
    public string? Comment { get; set; }

    public Material? Material { get; set; }
    public Warehouse? Warehouse { get; set; }
    public Supplier? Supplier { get; set; } 
}