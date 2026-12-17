using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models;

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    public List<Asset> Assets { get; set; } = new();
}
