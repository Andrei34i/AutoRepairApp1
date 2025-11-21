using AutoRepairApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}
