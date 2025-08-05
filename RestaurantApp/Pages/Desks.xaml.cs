using Microsoft.Maui.Controls.Shapes;
using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class Desks : ContentPage, IQueryAttributable
{
    private int _restaurantId;
    private string _token;
    private int _userId;

    // Ürün ve adetlerini tutmak için dictionary
    private Dictionary<int, int> _productQuantities = new();

    // Hafızada ürün listesi, fiyat bilgisi için (OrderCreateRequest hazırlanırken kullanacağız)
    private List<Product> _loadedProducts = new();

    public Desks()
    {
        InitializeComponent();
    }

    // Parametreleri önceki sayfadan al
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("restaurantId", out var restaurantIdObj))
        {
            var restaurantIdStr = restaurantIdObj as string;
            if (int.TryParse(restaurantIdStr, out var restaurantId))
                _restaurantId = restaurantId;
        }

        if (query.TryGetValue("token", out var tokenObj))
            _token = tokenObj as string;

        if (query.TryGetValue("userId", out var userIdObj))
        {
            var userIdStr = userIdObj as string;
            if (int.TryParse(userIdStr, out var userId))
                _userId = userId;
        }

        // Sayfa yüklendiğinde masaları ve ürünleri getir
        await LoadDesksAsync();
        await LoadProductsByCategoriesAsync();
    }


    private async Task LoadDesksAsync()
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

        string url = $"https://localhost:7000/api/desks?restaurantId={_restaurantId}";
        var desks = await http.GetFromJsonAsync<List<Desk>>(url);

        TablePicker.Items.Clear();

        if (desks != null)
        {
            foreach (var desk in desks.Where(d => !d.IsFull))
            {
                TablePicker.Items.Add($"{desk.DeskName} - 🟢 BOŞ");
            }
        }
    }

    private async void BackToBack(object sender, EventArgs e)
    {
        // Navigation Stack'ten bir önceki sayfaya dön
        await Shell.Current.GoToAsync("///WaiterPanel");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!string.IsNullOrWhiteSpace(_token))
        {
            await LoadDesksAsync();
            await LoadProductsByCategoriesAsync();
        }
    }

    private async Task LoadProductsByCategoriesAsync()
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

        string url = $"https://localhost:7000/api/restaurants/getproductsbycategories?Id={_restaurantId}";
        var responseList = await http.GetFromJsonAsync<List<ProductCategoryResponse>>(url);
        var response = responseList?.FirstOrDefault();

        ProductsGrid.Children.Clear();
        ProductsGrid.RowDefinitions.Clear();
        ProductsGrid.ColumnDefinitions.Clear();

        int row = 0;
        int colCount = 2; // Her satırda 2 ürün gösterilecek

        if (response != null)
        {
            _loadedProducts = response.Products; // Ürünleri kaydet

            foreach (var category in response.Categories)
            {
                // Kategori başlığı ekle
                ProductsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var categoryLabel = new Label
                {
                    Text = category,
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#8B4513"),
                    BackgroundColor = Color.FromArgb("#F5E6D3"),
                    Padding = new Thickness(15, 10),
                    HorizontalTextAlignment = TextAlignment.Center
                };
                ProductsGrid.Add(categoryLabel, 0, row);
                Grid.SetColumnSpan(categoryLabel, colCount);

                row++;

                // O kategoriye ait ürünleri bul
                var categoryProducts = response.Products.Where(p => p.ProductCategory.CategoryName == category).ToList();

                int col = 0;
                foreach (var product in categoryProducts)
                {
                    if (col == 0)
                        ProductsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                    // Ürün kartı oluştur
                    var border = new Border
                    {
                        BackgroundColor = Colors.White,
                        StrokeThickness = 1,
                        Stroke = Color.FromArgb("#D4A574"),
                        Padding = 12,
                        StrokeShape = new RoundRectangle { CornerRadius = 12 },
                        Shadow = new Shadow
                        {
                            Brush = Color.FromArgb("#8B4513"),
                            Opacity = 0.1f,
                            Radius = 5,
                            Offset = new Point(0, 2)
                        }
                    };

                    var stack = new StackLayout { Spacing = 6 };

                    stack.Children.Add(new Label
                    {
                        Text = "🍽️",
                        FontSize = 32,
                        HorizontalOptions = LayoutOptions.Center
                    });
                    stack.Children.Add(new Label
                    {
                        Text = product.ProductName,
                        FontSize = 14,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#8B4513"),
                        HorizontalOptions = LayoutOptions.Center
                    });
                    stack.Children.Add(new Label
                    {
                        Text = $"₺{product.ProductPrice}",
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#D4A574"),
                        HorizontalOptions = LayoutOptions.Center
                    });
                    stack.Children.Add(new Label
                    {
                        Text = product.ProductDescription,
                        FontSize = 11,
                        TextColor = Color.FromArgb("#A0522D"),
                        Opacity = 0.8,
                        HorizontalOptions = LayoutOptions.Center,
                        MaxLines = 2,
                        LineBreakMode = LineBreakMode.WordWrap
                    });

                    // Adet seçme butonları ve label
                    var adetGrid = new Grid { Margin = new Thickness(0, 5, 0, 0), ColumnSpacing = 8 };
                    adetGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
                    adetGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
                    adetGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });

                    var minusButton = new Button
                    {
                        Text = "−",
                        FontSize = 18,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Colors.White,
                        BackgroundColor = Color.FromArgb("#CD853F"),
                        CornerRadius = 15,
                        HeightRequest = 30,
                        WidthRequest = 30,
                        Padding = 0
                    };

                    var adetLabel = new Label
                    {
                        Text = "0",
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#8B4513"),
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    };

                    var plusButton = new Button
                    {
                        Text = "+",
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Colors.White,
                        BackgroundColor = Color.FromArgb("#32CD32"),
                        CornerRadius = 15,
                        HeightRequest = 30,
                        WidthRequest = 30,
                        Padding = 0
                    };

                    // Butonlara tıklama eventleri ekle
                    minusButton.Clicked += (s, e) =>
                    {
                        int currentQty = int.Parse(adetLabel.Text);
                        if (currentQty > 0)
                        {
                            currentQty--;
                            adetLabel.Text = currentQty.ToString();
                            _productQuantities[product.Id] = currentQty;
                            UpdateTotals(_loadedProducts);
                        }
                    };

                    plusButton.Clicked += (s, e) =>
                    {
                        int currentQty = int.Parse(adetLabel.Text);
                        currentQty++;
                        adetLabel.Text = currentQty.ToString();
                        _productQuantities[product.Id] = currentQty;
                        UpdateTotals(_loadedProducts);
                    };

                    adetGrid.Add(minusButton, 0, 0);
                    adetGrid.Add(adetLabel, 1, 0);
                    adetGrid.Add(plusButton, 2, 0);

                    stack.Children.Add(adetGrid);
                    border.Content = stack;

                    ProductsGrid.Add(border, col, row);

                    col++;
                    if (col >= colCount)
                    {
                        col = 0;
                        row++;
                    }
                }
                if (col > 0) row++; // Son satırda eksik ürün varsa satırı tamamla
            }
        }

        // Toplamları sıfırla
        _productQuantities.Clear();
        UpdateTotals(_loadedProducts);
    }

    // Toplam ürün adedi ve toplam fiyatı hesapla ve label'lara yazdır
    private void UpdateTotals(List<Product> products)
    {
        int totalQuantity = 0;
        decimal totalPrice = 0m;

        foreach (var kvp in _productQuantities)
        {
            int productId = kvp.Key;
            int qty = kvp.Value;
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                totalQuantity += qty;
                totalPrice += qty * product.ProductPrice;
            }
        }

        TotalQuantityLabel.Text = $"Ürün: {totalQuantity}";
        TotalPriceLabel.Text = $"Toplam: ₺{totalPrice:0.00}";
    }

    private async void OnConfirmOrderClicked(object sender, EventArgs e)
    {
        if (TablePicker.SelectedItem == null)
        {
            await DisplayAlert("Hata", "Lütfen bir masa seçin.", "Tamam");
            return;
        }

        string selectedDeskName = TablePicker.SelectedItem.ToString().Split(" - ")[0]; // "Masa 1 - 🟢 BOŞ" -> "Masa 1"

        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

        // Masaları tekrar çek
        string deskUrl = $"https://localhost:7000/api/desks?restaurantId={_restaurantId}";
        var desks = await http.GetFromJsonAsync<List<Desk>>(deskUrl);

        var selectedDesk = desks?.FirstOrDefault(d => d.DeskName == selectedDeskName);
        if (selectedDesk == null || selectedDesk.Id == null)
        {
            await DisplayAlert("Hata", "Masa bulunamadı.", "Tamam");
            return;
        }

        int deskId = selectedDesk.Id.Value;

        // Sipariş ürünleri hazırlanıyor
        var orderItems = _productQuantities
            .Where(p => p.Value > 0)
            .Select(kvp => {
                var product = _loadedProducts.FirstOrDefault(x => x.Id == kvp.Key);
                return new OrderItemCreateRequest
                {
                    ProductId = kvp.Key,
                    Quantity = kvp.Value,
                    TotalPrice = (int)(kvp.Value * (product?.ProductPrice ?? 0))
                };
            })
            .ToList();

        if (orderItems.Count == 0)
        {
            await DisplayAlert("Hata", "Sepet boş.", "Tamam");
            return;
        }

        int totalPrice = orderItems.Sum(x => x.TotalPrice);

        var order = new OrderCreateRequest
        {
            WaiterId = _userId, // Burayı dinamik yapmak senin tercihin
            OrderStatusId = 1,
            OrderDate = DateTime.Now,
            TotalPrice = totalPrice,
            OrderNote = OrderNotesEntry.Text ?? string.Empty,
            IsCanceled = false,
            IsHidden = false,
            DeskId = deskId,
            OrderItems = orderItems
        };

        string orderUrl = "https://localhost:7000/api/orders";
        var response = await http.PostAsJsonAsync(orderUrl, order);

        if (response.IsSuccessStatusCode)
        {
            await DisplayAlert("Başarılı", "Sipariş gönderildi.", "Tamam");

            // İstersen sipariş sonrası sayfaya dön veya temizle
            await Shell.Current.GoToAsync("///WaiterPanel");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            await DisplayAlert("Hata", $"Sipariş gönderilemedi:\n{errorContent}", "Tamam");
        }
    }
}

// MODELLER

public class Desk
{
    public int? Id { get; set; }
    public string DeskName { get; set; }
    public bool IsFull { get; set; }
}

public class ProductCategoryResponse
{
    public List<Product> Products { get; set; }
    public List<string> Categories { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public decimal ProductPrice { get; set; }
    public int RestaurantId { get; set; }
    public int ProductCategoryId { get; set; }
    public ProductCategories ProductCategory { get; set; }
}

public class ProductCategories
{
    public int Id { get; set; }
    public string CategoryName { get; set; }
}

public class OrderCreateRequest
{
    public int WaiterId { get; set; }
    public int OrderStatusId { get; set; }
    public DateTime OrderDate { get; set; }
    public int TotalPrice { get; set; }
    public string OrderNote { get; set; }
    public bool IsCanceled { get; set; }
    public bool IsHidden { get; set; }
    public int DeskId { get; set; }
    public List<OrderItemCreateRequest> OrderItems { get; set; }
}

public class OrderItemCreateRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int TotalPrice { get; set; }

 }

