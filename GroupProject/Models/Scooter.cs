using System.ComponentModel.DataAnnotations;

namespace GroupProject.Models;

public class Scooter
{
    [Key]
    public int Id { get; set; }
    
    public string Condition { get; set; }
    
    public string Color { get; set; }
    
    public string RentalStatus { get; set; }
}