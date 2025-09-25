using System;

namespace BookingApp.Services.Dtos;

public class ReservationDto
{
    public int ReservationId { get; set; }
    public string AccommodationName { get; set; }
    public int NumberOfNights { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate => CheckInDate.AddDays(NumberOfNights);   //automatically calculated property
    public bool CanBeRated { get; set; }  // true ako nije proslo 5 dana od boravka i nije vec ocenjen
    public bool CanBeRescheduled { get; set; } //true ako nije jos zapoceo boravak, moze se vise puta poslati zahtev??
    
    public bool CanBeCancelled { get; set; }  //true ako je ostalo bar 24h do boravka ili neki drugi broj dana ako je tako vlasnik odredio
    public bool IsCanceled { get; set; }
    public string FirstImagePath { get; set; }
    public DateTime? CancelUntil { get; set; }
    public DateTime? RescheduleUntil { get; set; }
    public DateTime? RateUntil { get; set; }

    
}