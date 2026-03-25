using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace General.Data.Types;

[Table("todos")]
public class Todo : Entity
{
    [Column("name")]
    [MaxLength(256)]
    public string? Name  { get; set; }
    
    [Column("is_complete")]
    public bool IsComplete { get; set; }
}