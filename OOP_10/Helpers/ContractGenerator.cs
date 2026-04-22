using System.Text;
using RealEstateAgency.Models;

namespace RealEstateAgency.Helpers
{
    public static class ContractGenerator
    {
        public static string GenerateContract(Apartment apt, Buyer buyer, Agent agent)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ДОГОВОР КУПЛИ-ПРОДАЖИ НЕДВИЖИМОСТИ");
            sb.AppendLine($"Дата: {System.DateTime.Now:yyyy-MM-dd}");
            sb.AppendLine("1. СТОРОНЫ ДОГОВОРА:");
            sb.AppendLine($"   Покупатель: {buyer.FullName}, телефон: {buyer.Phone}");
            sb.AppendLine($"   Продавец: {apt.Seller?.FullName ?? "ID продавца: " + apt.SellerId}");
            sb.AppendLine($"   Агент: {agent.FullName} (Комиссия: {agent.CommissionRate:P})");
            sb.AppendLine("2. ОБЪЕКТ НЕДВИЖИМОСТИ:");
            sb.AppendLine($"   Адрес: {apt.Address}");
            sb.AppendLine($"   Комнат: {apt.Rooms}, Площадь: {apt.Area} м², Этаж: {apt.Floor}");
            sb.AppendLine($"3. ЦЕНА: {apt.Price:C}");
            sb.AppendLine($"4. КОМИССИЯ АГЕНТА: {apt.Price * agent.CommissionRate:C}");
            sb.AppendLine("5. УСЛОВИЯ: Применяются стандартные условия купли-продажи недвижимости.");
            return sb.ToString();
        }
    }
}