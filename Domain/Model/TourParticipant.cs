namespace BookingApp.Domain.Model;

public class TourParticipant
{
    public int Id { get; set; } // može da se koristi ako želiš da ih čuvaš u bazi ili fajlu

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public int Age { get; set; }

    // Pomoćna svojstva
    public string FullName => $"{FirstName} {LastName}";
}