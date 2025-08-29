using System;
using System.ComponentModel.DataAnnotations;

namespace Charging.Models
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string Name { get; set; }

        public string Model { get; set; }

        [Required]
        public DateTime LastChargeDate { get; set; }

        [Required]
        public DateTime NextChargeDate { get; set; }

        public string Mode { get; set; }

        public string Status { get; set; }

        public string ImagePath { get; set; }

        public string Location { get; set; }

        public bool NeedsCharging
        {
            get { return DateTime.Now >= NextChargeDate; }
        }

        public bool IsOverdue
        {
            get { return DateTime.Now > NextChargeDate.AddDays(1); }
        }
    }
}