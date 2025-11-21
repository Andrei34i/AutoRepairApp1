namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class OrderPart
    {
        public int OrderPartId { get; set; }
        public int OrderId { get; set; }
        public int PartId { get; set; }
        public int Quantity { get; set; }
        public Part Part { get; set; }
    }
}