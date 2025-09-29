public class NotificationDto
{
    public string Message { get; set; }
    public string ActionType { get; set; } // "AddAccommodation", "RemoveAccommodation", "OpenForum"
    public int? AccommodationId { get; set; } // ako je relevantno
    public string Location { get; set; } // lokacija smeštaja
}