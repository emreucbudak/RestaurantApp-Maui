using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class DeskForAdd
    {
        public string DeskName { get; set; }
        public int RestaurantId { get; set; }
        public bool IsFull { get; set; }
    }
}
