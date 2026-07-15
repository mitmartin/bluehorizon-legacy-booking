using System;

namespace BlueHorizon.LegacyBooking.Models
{
    public class Booking
    {
        public string ConfirmationNumber { get; set; }
        public string SailingCode { get; set; }
        public string GuestName { get; set; }
        public int Guests { get; set; }
        public string CabinClass { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public DateTime CreatedUtc { get; set; }
    }
}
