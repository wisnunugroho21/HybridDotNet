using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace General.Data.Types;

[Table("user_accounts")]
public class User : Entity
{
    [Column("user_name")]
    [MaxLength(50)]
    public required string Username  { get; set; }
    
    [Column("password")]
    [JsonIgnore]
    public required string Password  { get; set; }
    
    [Column("name")]
    [MaxLength(256)]
    public string? Name { get; set; }
    
    [Column("role")]
    [MaxLength(100)]
    public string? Role { get; set; }
}