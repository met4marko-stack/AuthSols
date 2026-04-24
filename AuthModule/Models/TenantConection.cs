using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthModule.Models;

public class TenantConection
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(2048)]
    public string DataBaseName { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Index { get; set; } = string.Empty; 
}