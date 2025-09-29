using BookingApp.Serializer;


namespace BookingApp.Model
{
    public class AccommodationStatistics : ISerializable
    {
        private int _accommodationId;
        public int ReservationsCount { get; set; }
        public int CancellationsCount { get; set; }
        public int ReschedulingsCount { get; set; }
        public string[] ToCSV()
        {
            throw new System.NotImplementedException();
        }

        public void FromCSV(string[] values)
        {
            throw new System.NotImplementedException();
        }
    }
}