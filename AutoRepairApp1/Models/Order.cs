using System;
using System.Collections.Generic;

namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CarId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public Car Car { get; set; }
        public Client Client { get; set; }
        public List<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
        public List<OrderWork> OrderWorks { get; set; } = new List<OrderWork>();
    }
}