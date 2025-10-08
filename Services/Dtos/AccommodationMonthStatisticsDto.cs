namespace BookingApp.Services.Dtos;

    public class AccommodationStatisticMonthDto
    {
        public int TotalReservations { get; set; }
        public int CancelledReservations { get; set; }
        public int MovedReservations { get; set; }
        public string Month { get; set; }
        public double OccupancyRate { get; set; }
        public bool IsMostOccupied { get; set; }

        public AccommodationStatisticMonthDto(int totalReservations, int cancelledReservations, int movedReservations, string month, double occupancyRate,  bool isMostOccupied)
        {
            TotalReservations = totalReservations;
            CancelledReservations = cancelledReservations;
            MovedReservations = movedReservations;
            Month = month;
            OccupancyRate = occupancyRate;
            IsMostOccupied = isMostOccupied;
        }
    }
