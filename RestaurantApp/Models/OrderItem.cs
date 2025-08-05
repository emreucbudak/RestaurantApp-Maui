using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class OrderItem
    {
        [JsonPropertyName("productName")]
        public string ProductName { get; set; } = "";

        [JsonPropertyName("quentity")]  // API hatası gibi görünüyor ama düzeltmek senin elinde değil
        public int Quantity { get; set; }

        [JsonPropertyName("productPrice")]
        public int Price { get; set; }
    }
}
