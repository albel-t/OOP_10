using System;
using System.Windows;

namespace RealEstateAgency.Models
{
    public class Apartment
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public int Rooms { get; set; }
        public double Area { get; set; }
        public double Price { get; set; }
        public int Floor { get; set; }
        public int SellerId { get; set; }
        public virtual Seller Seller { get; set; }

        public override string ToString() => $"{Address} | {Rooms} комнаты, {Area}m², {Price:C}";
    }
}