using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RestaurantApp.Models
{
    public class OrderResponse
    {
        [JsonPropertyName("id")]
        public int OrderId { get; set; }

        [JsonPropertyName("totalPrice")]
        public int TotalPrice { get; set; }

        [JsonPropertyName("deskName")]
        public string DeskName { get; set; } = "";

        [JsonPropertyName("orderNotes")]
        public string? OrderNote { get; set; }  // null olabilir

        [JsonPropertyName("products")]
        public List<OrderItem> OrderItems { get; set; } = new();

        [JsonPropertyName("waiterName")]
        public string WaiterName { get; set; } = "";

        [JsonPropertyName("orderStatusName")]
        public string Status { get; set; } = "";
        [JsonPropertyName("orderDate")]
        public DateTime OrderDate { get; set; }
    }
}
