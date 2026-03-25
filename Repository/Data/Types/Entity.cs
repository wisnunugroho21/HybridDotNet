using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace General.Data.Types;

public class Entity
{
    [Key]
    [DatabaseGenerated((DatabaseGeneratedOption.Identity))]
    [Column("id")]
    public long Id { get; set; }
}