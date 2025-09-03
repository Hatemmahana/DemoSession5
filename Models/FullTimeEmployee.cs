using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession5.Models
{
    internal class FullTimeEmployee:Employee
    {
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }

    }
}
