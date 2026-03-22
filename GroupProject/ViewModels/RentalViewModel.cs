using GroupProject.Models;

namespace GroupProject.ViewModels;

public class RentalViewModel
{
    public Scooter ScooterObj { get; set; }
    public int UserId { get; set; }
    public int RentalId { get; set; }
    public Rental RentalObj { get; set; }
}