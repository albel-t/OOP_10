namespace RealEstateAgency.Models
{
    public class Agent
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public double CommissionRate { get; set; } = 0.03; // 3%
        public override string ToString() => $"{FullName} (комиссия: {CommissionRate:P})";
    }
}