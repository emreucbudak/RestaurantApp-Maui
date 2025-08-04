using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class GetAllFoodsFromRestaurantResponse
    {
        public List<Product> Products { get; set; }
        public List<string> Categories { get; set; }
    }
}
