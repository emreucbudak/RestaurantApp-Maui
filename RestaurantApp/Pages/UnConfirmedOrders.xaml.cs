using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace RestaurantApp.Pages
{
    public partial class UnConfirmedOrders : ContentPage, IQueryAttributable
    {
        private string token = "";
        private int restaurantId = 0;

        private readonly string apiUrl = "https://localhost:7000/api/orders";

        public UnConfirmedOrders()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("token", out var tokenObj) && tokenObj is string t)
                token = t;

            if (query.TryGetValue("restaurantId", out var restObj) &&
                int.TryParse(restObj?.ToString(), out var rid))
                restaurantId = rid;

            LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            if (restaurantId == 0 || string.IsNullOrWhiteSpace(token))
                return;

            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{apiUrl}?restaurantId={restaurantId}";
                var orders = await client.GetFromJsonAsync<List<OrderResponse>>(url);

                OrdersStack.Children.Clear();

                if (orders == null || orders.Count == 0)
                {
                    OrdersStack.Children.Add(new Label
                    {
                        Text = "Hiç onaylanmamış sipariş yok.",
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
                    OrdersStack.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Siparişler alınamadı: {ex.Message}", "Tamam");
            }
        }

        private View CreateOrderCard(OrderResponse order)
        {
            var stack = new VerticalStackLayout { Spacing = 6 };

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
                TextColor = Colors.DarkSlateGray
            });

            if (!string.IsNullOrWhiteSpace(order.OrderNote))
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

            // Butonlar
            var buttonsPanel = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.End,
                Margin = new Thickness(0, 10, 0, 0)
            };

            var approveButton = new Button
            {
                Text = "✅ Onayla",
                BackgroundColor = Colors.ForestGreen,
                TextColor = Colors.White,
                CornerRadius = 15,
                HeightRequest = 35,
                WidthRequest = 100,

            };
            approveButton.Clicked += async (s, e) =>
            {
                await AddOrder(order.OrderId);
            };


            var cancelButton = new Button
            {
                Text = "❌ İptal Et",
                BackgroundColor = Colors.Crimson,
                TextColor = Colors.White,
                CornerRadius = 15,
                HeightRequest = 35,
                WidthRequest = 100
            };
            cancelButton.Clicked += async (s, e) =>
            {
                await CancelOrder(order.OrderId);
            };

            buttonsPanel.Children.Add(approveButton);
            buttonsPanel.Children.Add(cancelButton);
            stack.Add(buttonsPanel);

            return new Border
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
                },
                Content = stack
            };
        }

        private async Task CancelOrder(int orderId)
        {
            var confirm = await DisplayAlert("Sipariş İptali", $"Sipariş {orderId} iptal edilsin mi?", "Evet", "Hayır");
            if (!confirm) return;

            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{apiUrl}?id={orderId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Başarılı", $"Sipariş {orderId} başarıyla iptal edildi.", "Tamam");
                    LoadOrdersAsync();
                }
                else
                {
                    await DisplayAlert("Hata", $"İptal başarısız: {response.ReasonPhrase}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Bir hata oluştu: {ex.Message}", "Tamam");
            }
        }

        private async Task AddOrder(int orderId)
        {
            var confirm = await DisplayAlert("Sipariş Onayı", $"Sipariş {orderId} onaylansın mı?", "Evet", "Hayır");
            if (!confirm) return;

            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{apiUrl}?id={orderId}"; // 👈 Query string olarak gönderiliyor

                var response = await client.PutAsync(url, null); // 👈 Body gönderilmiyor

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Başarılı", $"Sipariş {orderId} başarıyla onaylandı.", "Tamam");
                    await LoadOrdersAsync(); // 👈 Await eklenmeli
                }
                else
                {
                    await DisplayAlert("Hata", $"Onaylama başarısız: {response.ReasonPhrase}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Bir hata oluştu: {ex.Message}", "Tamam");
            }
        }

        public class OrderItem
        {
            [JsonPropertyName("productName")]
            public string ProductName { get; set; } = "";

            [JsonPropertyName("quentity")]
            public int Quantity { get; set; } // ← JSON'da "quentity", ama modelde doğru şekilde "Quantity"

            [JsonPropertyName("price")]
            public decimal Price { get; set; }
        }

        public class OrderResponse
        {
            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }

            [JsonPropertyName("totalPrice")]
            public decimal TotalPrice { get; set; }

            [JsonPropertyName("deskName")]
            public string DeskName { get; set; }

            [JsonPropertyName("orderNote")]
            public string? OrderNote { get; set; }

            [JsonPropertyName("orderItems")]
            public List<OrderItem> OrderItems { get; set; } = new();

            [JsonPropertyName("waiterName")]
            public string WaiterName { get; set; } = "";

            [JsonPropertyName("status")]
            public string OrderStatus { get; set; } = ""; // JSON'da "status" ama senin UI'de "OrderStatus"
        }
    
    private void OnBacksButton(object sender, EventArgs e)
        {
            // Navigation Stack'ten bir önceki sayfaya dön
            Shell.Current.GoToAsync("///BossPanel");
        }
    } }


