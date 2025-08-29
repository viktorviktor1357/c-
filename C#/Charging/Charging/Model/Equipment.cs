using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charging.Model
{
    public class Equipment
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public double ActiveModeHours { get; set; }
        public double PassiveModeHours { get; set; }
        public DateTime LastCharged { get; set; }
    }
}
