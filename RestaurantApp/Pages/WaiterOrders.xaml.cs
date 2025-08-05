using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace RestaurantApp.Pages
{
    public partial class WaiterOrders : ContentPage, IQueryAttributable
    {
        private string token = "";
        private int restaurantId = 0;
        private int userId = 0;

        private readonly string apiUrl = "https://localhost:7000/api/orders/unconfirmedwaiters";

        public WaiterOrders()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("token", out var tokenObj) && tokenObj is string tokenValue)
                token = tokenValue;

            if (query.TryGetValue("restaurantId", out var restaurantIdObj) &&
                int.TryParse(restaurantIdObj?.ToString(), out int rid))
                restaurantId = rid;

            if (query.TryGetValue("userId", out var userIdObj) &&
                int.TryParse(userIdObj?.ToString(), out int uid))
                userId = uid;

            LoadOrdersAsync();
        }

        private async void LoadOrdersAsync()
        {
            if (string.IsNullOrWhiteSpace(token) || restaurantId == 0 || userId == 0)
                return;

            try
            {
                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{apiUrl}?restaurantId={restaurantId}&waiterId={userId}";
                var orders = await client.GetFromJsonAsync<List<OrderResponse>>(url);

                OrdersContainer.Children.Clear();

                if (orders == null || orders.Count == 0)
                {
                    OrdersContainer.Children.Add(new Label
                    {
                        Text = "Sipariş bulunamadı.",
                        HorizontalOptions = LayoutOptions.Center,
                        TextColor = Colors.Gray,
                        FontAttributes = FontAttributes.Italic,
                        Margin = new Thickness(10)
                    });
                    return;
                }

                foreach (var order in orders)
                {
                    var card = CreateOrderCard(order);
                    OrdersContainer.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Siparişler yüklenirken hata oluştu: {ex.Message}", "Tamam");
            }
        }

        public class OrderResponse
        {
            public int OrderId { get; set; }
            public decimal TotalPrice { get; set; }
            public string DeskName { get; set; }
            public string? OrderNote { get; set; }
            public List<OrderItem> OrderItems { get; set; } = new();
            public string OrderStatus { get; set; } = "";
        }

        public class OrderItem
        {
            public string ProductName { get; set; } = "";
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        private View CreateOrderCard(OrderResponse order)
        {
            var border = new Border
            {
                BackgroundColor = Colors.White,
                Stroke = Colors.BurlyWood,
                StrokeThickness = 2,
                Padding = new Thickness(15),
                Margin = new Thickness(0, 5),
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Shadow = new Shadow
                {
                    Brush = new SolidColorBrush(Color.FromRgba(139, 69, 19, 38)),
                    Radius = 5,
                    Offset = new Point(0, 2)
                }
            };

            var stack = new VerticalStackLayout { Spacing = 8 };

            stack.Add(new Label
            {
                Text = $"Masa: {order.DeskName}",
                FontAttributes = FontAttributes.Bold,
                FontSize = 16,
                TextColor = Colors.BurlyWood
            });

            stack.Add(new Label
            {
                Text = $"Toplam: {order.TotalPrice} ₺",
                FontSize = 14,
                TextColor = Colors.DarkGoldenrod
            });

            stack.Add(new Label
            {
                Text = $"Durum: {order.OrderStatus}",
                FontSize = 13,
                TextColor = Colors.DarkSlateGray,
                FontAttributes = FontAttributes.Italic
            });

            if (!string.IsNullOrEmpty(order.OrderNote))
            {
                stack.Add(new Label
                {
                    Text = $"Not: {order.OrderNote}",
                    FontSize = 12,
                    TextColor = Colors.SaddleBrown
                });
            }

            var itemsStack = new VerticalStackLayout { Spacing = 4 };
            foreach (var item in order.OrderItems)
            {
                itemsStack.Add(new Label
                {
                    Text = $"• {item.ProductName} x{item.Quantity} ({item.Price} ₺)",
                    FontSize = 12,
                    TextColor = Colors.Sienna
                });
            }
            stack.Add(itemsStack);

            var buttonsPanel = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.End
            };

            void AddButton(string text, Color bgColor, int newStatus)
            {
                var button = new Button
                {
                    Text = text,
                    BackgroundColor = bgColor,
                    TextColor = Colors.White,
                    CornerRadius = 15,
                    HeightRequest = 35,
                    WidthRequest = 120
                };
                button.Clicked += async (s, e) => await UpdateOrderStatus(order.OrderId, newStatus);
                buttonsPanel.Add(button);
            }

            // Duruma göre buton ekleme
            switch (order.OrderStatus)
            {
                case "Onay Bekliyor":
                    AddButton("❌ İptal Et", Colors.Crimson, 6); // Örnek: 0 = iptal durumu
                    break;

                case "Hazırlanıyor":
                    // Buton yok
                    break;

                case "Hazırlandı":
                    AddButton("✅ Teslim Edildi", Colors.MediumSeaGreen, 7); // 4 = teslim edildi
                    break;

                case "Teslim Edildi":
                    AddButton("💰 Ödeme Bekleniyor", Colors.ForestGreen, 4); // 5 = ödeme bekleniyor
                    break;
            }

            if (buttonsPanel.Children.Count > 0)
                stack.Add(buttonsPanel);

            border.Content = stack;
            return border;
        }

        private async Task UpdateOrderStatus(int orderId, int newStatus)
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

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
                    LoadOrdersAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Hata", $"Durum güncellenemedi: {error}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Sunucu hatası: {ex.Message}", "Tamam");
            }
        }

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///WaiterPanel");
        }
    }
}
