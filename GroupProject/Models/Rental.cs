using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroupProject.Models;

public class Rental
{
    [Key] public int Id { get; set; }
    [Required] public string DateRented { get; set; }
    [Required] public string RentExpirationDate { get; set; }
    [Required] public int UserId { get; set; }
    [Required] public int ScooterId {  get; set; }
    public bool? IsComplete { get; set; }
    public string? Notes { get; set; }
    public string? ScooterName { get; set; }
}