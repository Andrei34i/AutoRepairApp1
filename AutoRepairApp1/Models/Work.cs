namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class Work
    {
        public int WorkId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int? CategoryId { get; set; }
        public Category Category { get; set; }
    }
}