using System;

namespace RealEstateAgency.Models
{
    public class Deal
    {
        public int Id { get; set; }
        public int ApartmentId { get; set; }
        public int BuyerId { get; set; }
        public int AgentId { get; set; }
        public DateTime DealDate { get; set; }
        public double FinalPrice { get; set; }
        public double AgentCommission => FinalPrice * (Agent?.CommissionRate ?? 0.03);

        public virtual Apartment Apartment { get; set; }
        public virtual Buyer Buyer { get; set; }
        public virtual Agent Agent { get; set; }
    }
}