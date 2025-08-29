using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Charging.Model
{
    public class ChargeRecord
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public string Mode { get; set; } // "Active" or "Passive"
        public DateTime ChargeDate { get; set; }
        public int UserId { get; set; }
    }

}
