using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class ProductCategory
    {
        public string CategoryName { get; set; }
        public int Id { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();

    }

}
