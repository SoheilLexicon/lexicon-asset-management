using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Models;

public class Asset
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Brand { get; set; } = "";
    [Required, StringLength(100)]
    public string Model { get; set; } = "";
    [Required, StringLength(100)]
    public string Office { get; set; } = "";
    [DataType(DataType.Date)]
    public DateTime PurchaseDate { get; set; } = DateTime.Today;
    [Precision(12, 2), Range(0, 10000000)]
    public decimal PriceSEK { get; set; }
    [Required, StringLength(30)]
    public string Status { get; set; } = "Available";
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
