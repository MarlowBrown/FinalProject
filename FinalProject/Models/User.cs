using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class User
{
    [Key]
    [Required]
    public int UserId { get; set; }
    
    [Required]
    [MaxLength(20)]
    public required string FirstName { get; set; }
    
    [Required]
    [MaxLength(20)]
    public required string LastName { get; set; }
    
    [Required]
    [MaxLength(20)]
    public required string UserName { get; set; }
    public string Username { get; internal set; }
    [Required]
    [MaxLength(20)]
    public required string Password { get; set; }
    
    [Required]
    public bool IsAdmin { get; set; }
    
}