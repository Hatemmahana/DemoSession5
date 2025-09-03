using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession5.Models
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = null;
        public int? Age { get; set; }
        public string? Address { get; set; }
    }
}
