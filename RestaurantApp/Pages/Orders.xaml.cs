using RestaurantApp.Models;
using System.Text.Json;
using System.Web;

namespace RestaurantApp.Pages;

public partial class Orders : ContentPage, IQueryAttributable
{
    private string _token;
    private string _restaurantId;

    public Orders()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _restaurantId = query["restaurantId"] as string;
        _token = HttpUtility.UrlDecode(query["token"] as string);
        _ = LoadOrdersAsync();
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossPanel");
    }

    private async Task LoadOrdersAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            string url = $"https://localhost:7000/api/orders/getall?RestaurantId={_restaurantId}";
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var orders = JsonSerializer.Deserialize<List<OrderResponse>>(json);

                if (orders != null)
                {
                    OrdersStack.Children.Clear();

                    foreach (var order in orders)
                    {
                        OrdersStack.Children.Add(CreateOrderCard(order));
                    }
                }
            }
            else
            {
                await DisplayAlert("Hata", "Sipariş bilgisi alınamadı", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
    }

    private View CreateOrderCard(OrderResponse order)
    {
        var itemsStack = new StackLayout
        {
            Spacing = 3
        };
        foreach (var item in order.OrderItems)
        {
            itemsStack.Children.Add(new Label
            {
                Text = $"- {item.ProductName} x{item.Quantity} ({item.Price}₺)",
                FontSize = 14,
                TextColor = Color.FromArgb("#555555")
            });
        }

        var cardBorder = new Border
        {
            Stroke = Color.FromArgb("#E0E0E0"),
            StrokeThickness = 1,
            Padding = 15,
            Margin = new Thickness(12, 8),
            BackgroundColor = Color.FromArgb("#FAFAFA"),
            Shadow = new Shadow
            {
                Brush = Brush.Black,
                Opacity = 0.1f,
                Offset = new Point(0, 3),
                Radius = 6
            },
            Content = new StackLayout
            {
                Spacing = 8,
                Children =
                {
                    new Label
                    {
                        Text = $"Masa: {order.DeskName}",
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 20,
                        TextColor = Color.FromArgb("#2C3E50")
                    },
                    new Label
                    {
                        Text = $"Garson: {order.WaiterName}",
                        FontSize = 16,
                        TextColor = Color.FromArgb("#34495E")
                    },
                    new Label
                    {
                        Text = $"Toplam: {order.TotalPrice} ₺",
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#16A085")
                    },
                    new Label
                    {
                        Text = $"Not: {order.OrderNote ?? "Yok"}",
                        FontSize = 14,
                        FontAttributes = FontAttributes.Italic,
                        TextColor = Color.FromArgb("#7F8C8D")
                    },
                    new Label
                    {
                        Text = $"Durum: {order.Status}",
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 14,
                        TextColor = Color.FromArgb("#2980B9")
                    },
                    new Label
                    {
                        Text = "Ürünler:",
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 16,
                        TextColor = Color.FromArgb("#34495E")
                    },
                    itemsStack,

                    CreateStatusButton(order)
                }
            }
        };

        return cardBorder;
    }

    private View CreateStatusButton(OrderResponse order)
    {
        switch (order.Status)
        {
            case "Hazırlanıyor":
                return new Button
                {
                    Text = "Hazırlandı",
                    BackgroundColor = Color.FromArgb("#27AE60"),
                    TextColor = Colors.White,
                    CornerRadius = 8,
                    HeightRequest = 40,
                    Command = new Command(async () => await UpdateOrderStatus(order.OrderId, 3))
                };

            case "Ödeme Bekleniyor":
                return new Button
                {
                    Text = "Ödeme Alındı",
                    BackgroundColor = Color.FromArgb("#2980B9"),
                    TextColor = Colors.White,
                    CornerRadius = 8,
                    HeightRequest = 40,
                    Command = new Command(async () => await UpdateOrderStatus(order.OrderId, 5))
                };

            default:
                return new BoxView { HeightRequest = 0 }; // Buton gösterme
        }
    }

    private async Task UpdateOrderStatus(int orderId, int newStatus)
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var request = new
            {
                OrderId = orderId,
                NewStatus = newStatus
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PutAsync("https://localhost:7000/api/orders/updatestatus", content);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Başarılı", "Sipariş durumu güncellendi.", "Tamam");
                await LoadOrdersAsync();
            }
            else
            {
                await DisplayAlert("Hata", "Durum güncellenemedi.", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
    }
}
