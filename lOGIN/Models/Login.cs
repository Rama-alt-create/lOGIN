using System.ComponentModel.DataAnnotations;
namespace Login.Models;

public class Login
{
    [Required]
    public string Username { get; set; }

    [Required]
    public string Password { get; set; }

    public string PasswordHash { get; set; }
}