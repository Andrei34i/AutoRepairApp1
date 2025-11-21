using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoRepairApp1.Models // Пространство имён проекта.AutoRepairApp.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Part> Parts { get; set; } = new List<Part>();
        public List<Work> Works { get; set; } = new List<Work>();
    }
}
