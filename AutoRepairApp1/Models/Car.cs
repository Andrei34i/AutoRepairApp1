namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp1.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public int ClientId { get; set; }
        public string VIN { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string LicensePlate { get; set; }
        public string VehicleType { get; set; }
        public decimal? PayloadCapacity { get; set; }
        public decimal? GrossWeight { get; set; }
        public string BodyType { get; set; }
        public Client Client { get; set; }
    }
}