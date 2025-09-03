using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession5.Models
{
    internal class PartTimeEmployee:Employee

    {
        public decimal HourRate { get; set; }
        public int CountOfHours { get; set; }
    }
}
