using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class ListProducts
    {
        [JsonPropertyName("productName")]
        public string ProductName { get; set; }

        [JsonPropertyName("productPrice")]
        public double ProductPrice { get; set; }

        [JsonPropertyName("quentity")]
        public int Quentity { get; set; }
    }
}
