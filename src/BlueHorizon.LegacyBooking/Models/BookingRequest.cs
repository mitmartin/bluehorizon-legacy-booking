namespace BlueHorizon.LegacyBooking.Models
{
    public class BookingRequest
    {
        public string SailingCode { get; set; }
        public string GuestName { get; set; }
        public int Guests { get; set; }
        public string CabinClass { get; set; }
    }
}
