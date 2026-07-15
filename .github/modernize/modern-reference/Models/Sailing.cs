using System;

namespace BlueHorizon.LegacyBooking.Models
{
    // MODERNIZED: nullable reference types + `required` members; DateTime -> DateOnly
    // for the calendar date. Behavior unchanged.
    public class Sailing
    {
        public required string Code { get; set; }
        public required string ShipName { get; set; }
        public required string Itinerary { get; set; }
        public required string DeparturePort { get; set; }
        public DateOnly DepartureDate { get; set; }
        public int Nights { get; set; }
        public decimal StartingPrice { get; set; }
        public int CabinsAvailable { get; set; }
    }
}
