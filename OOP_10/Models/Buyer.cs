namespace RealEstateAgency.Models
{
    public class Buyer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Requirement Requirement { get; set; }
        public override string ToString() => $"{FullName} - Находясь в поиске: {Requirement}";
    }
}