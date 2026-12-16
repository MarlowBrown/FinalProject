using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Models
{
    public class UserLogin
    {
        [Required(ErrorMessage = "You need to enter in a valid username")]
        public required string Username { get; set; }
        
        [Required(ErrorMessage = "You need to enter in a valid password")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
    }
}