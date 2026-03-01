using System.ComponentModel.DataAnnotations;

namespace GroupProject.Models;

public class Scooter
{
    [Key]
    public int Id { get; set; }
    [Required]
    public required string Condition { get; set; }
    [Required]
    public required string Color { get; set; }
    [Required]
    public required string RentalStatus { get; set; }
}