using RestaurantApp.Models;
using System.Text.Json.Serialization;

public class OrderViewModelForPage
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("orderDate")]
    public DateTime OrderDate { get; set; }

    [JsonPropertyName("products")]
    public List<ListProducts> Products { get; set; }

    [JsonPropertyName("totalPrice")]
    public double TotalPrice { get; set; }

    [JsonPropertyName("orderStatusName")]
    public string OrderStatusName { get; set; }

    [JsonPropertyName("waiterId")]
    public int WaiterId { get; set; }

    [JsonPropertyName("waiterName")]
    public string WaiterName { get; set; }

    [JsonPropertyName("deskName")]
    public string DeskName { get; set; }

    [JsonPropertyName("orderNotes")]
    public string OrderNotes { get; set; }
}