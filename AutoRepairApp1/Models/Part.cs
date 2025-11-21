namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class Part
    {
        public int PartId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public int StockQty { get; set; }
        public int? CategoryId { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
    }
}