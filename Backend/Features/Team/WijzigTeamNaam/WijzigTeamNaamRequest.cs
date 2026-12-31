using System.ComponentModel.DataAnnotations;
public class WijzigNaamRequest
{
    [Required]
    [StringLength(30, MinimumLength = 1)]
    public required string Naam { get; set; } = "";
}