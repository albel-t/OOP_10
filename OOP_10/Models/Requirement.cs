namespace RealEstateAgency.Models
{
    public class Requirement
    {
        public int MinRooms { get; set; } = 1;
        public int MaxRooms { get; set; } = 5;
        public double MinArea { get; set; } = 20;
        public double MaxArea { get; set; } = 200;
        public double MaxPrice { get; set; } = 500000;
        public int? PreferredFloor { get; set; } = null;

        public bool Matches(Apartment apt)
        {
            return apt.Rooms >= MinRooms && apt.Rooms <= MaxRooms &&
                   apt.Area >= MinArea && apt.Area <= MaxArea &&
                   apt.Price <= MaxPrice &&
                   (!PreferredFloor.HasValue || apt.Floor == PreferredFloor.Value);
        }

        public override string ToString() => $"{MinRooms}-{MaxRooms} rooms, {MinArea}-{MaxArea}m², max {MaxPrice:C}";
    }
}