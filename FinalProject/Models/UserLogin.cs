using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Models
{
    public class UserLogin
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}