namespace BookingApp.Services.Dtos;

public class ForumDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public string Status { get; set; }
    public bool IsUseful { get; set; }
    public bool IsUserCreator { get; set; } //da li je ulogovani korisnik kreator foruma
}