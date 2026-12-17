using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class UserRegistration
    {
        [Required(ErrorMessage = "You need to enter in a valid First Name")]
        public required string FirstName { get; set; }
        
        [Required(ErrorMessage = "You need to enter in a valid Last Name")]
        public required string LastName { get; set; }
        
        [Required(ErrorMessage = "You need to enter in a valid username")]
        public required string Username { get; set; }
        
        [Required(ErrorMessage = "You need to enter in a valid password")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
    }
}