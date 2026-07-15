using System;

namespace BlueHorizon.LegacyBooking.Models
{
    public class Sailing
    {
        public string Code { get; set; }
        public string ShipName { get; set; }
        public string Itinerary { get; set; }
        public string DeparturePort { get; set; }
        public DateTime DepartureDate { get; set; }
        public int Nights { get; set; }
        public decimal StartingPrice { get; set; }
        public int CabinsAvailable { get; set; }
    }
}
