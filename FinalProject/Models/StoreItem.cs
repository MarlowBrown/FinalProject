using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class StoreItem
{
    [Key]
    [Required]
    public int StoreItemId { get; set; }
    
    [Required]
    [MaxLength(40)]
    public required string Name { get; set; }
    
    [Required]
    [MaxLength(200)]
    public required string Description { get; set; }
    
    [Required]
    public float Price { get; set; }
}