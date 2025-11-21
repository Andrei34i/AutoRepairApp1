namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class OrderWork
    {
        public int OrderWorkId { get; set; }
        public int OrderId { get; set; }
        public int WorkId { get; set; }
        public Work Work { get; set; }
    }
}