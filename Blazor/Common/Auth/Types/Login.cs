using System.ComponentModel.DataAnnotations;

namespace Blazor.Common.Auth.Types;

public class Login
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter a username")]
    public required string Username { get; set; }
    
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter a password")]
    public required string Password { get; set; }
}