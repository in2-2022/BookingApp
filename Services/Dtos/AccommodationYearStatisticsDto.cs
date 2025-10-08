namespace BookingApp.Services.Dtos;

    public class AccommodationYearStatisticDto
    {
        public int Year { get; set; }          // Godina statistika
        public int TotalReservations { get; set; }
        public int CancelledReservations { get; set; }
        public int MovedReservations { get; set; }
        public double OccupancyRate { get; set; }
        public bool IsMostOccupied { get; set; }
        public AccommodationYearStatisticDto(int year, int total, int cancelled, int moved, double occupancyRate, bool isMostOccupied)
        {
            Year = year;
            TotalReservations = total;
            CancelledReservations = cancelled;
            MovedReservations = moved;
            OccupancyRate = occupancyRate;
            IsMostOccupied = isMostOccupied;
        }
    }
