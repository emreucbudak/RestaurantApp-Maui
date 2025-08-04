using RestaurantApp.Models;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace RestaurantApp.Pages
{
    public partial class Products : ContentPage, IQueryAttributable
    {
        private string _token;
        private int _restaurantId;

        public ObservableCollection<ProductCategory> CategoriesWithProducts { get; set; } = new ObservableCollection<ProductCategory>();

        public Products()
        {
            InitializeComponent();
            BindingContext = this;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("token", out var tokenObj))
                _token = tokenObj as string;

            if (query.TryGetValue("restaurantId", out var idObj) && int.TryParse(idObj.ToString(), out var id))
                _restaurantId = id;

            if (!string.IsNullOrEmpty(_token) && _restaurantId > 0)
                _ = LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                using var http = new HttpClient();
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

                var url = $"https://localhost:7000/api/Restaurants/getproductsbycategories?Id={_restaurantId}";
                var response = await http.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    // JSON bir liste dönüyor
                    var dataList = JsonSerializer.Deserialize<List<GetAllFoodsFromRestaurantResponse>>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    CategoriesWithProducts.Clear();

                    if (dataList != null && dataList.Any())
                    {
                        var data = dataList[0];

                        if (data.Categories != null && data.Products != null)
                        {
                            foreach (var categoryName in data.Categories)
                            {
                                var productsInCategory = data.Products
                                    .Where(p => p.ProductCategory != null &&
                                                p.ProductCategory.CategoryName == categoryName)
                                    .ToList();

                                CategoriesWithProducts.Add(new ProductCategory
                                {
                                    CategoryName = categoryName,
                                    Products = productsInCategory
                                });
                            }
                        }
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Hata", $"API hatası: {response.StatusCode}\n{error}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Kategoriler yüklenirken hata oluştu: {ex.Message}", "Tamam");
            }
        }

        private async void OnBackButton(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///BossPanel");
        }



        private async void OnAddButtonClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_token))
            {
                await DisplayAlert("Hata", "Token bilgisi bulunamadı!", "Tamam");
                return;
            }

            await Shell.Current.GoToAsync($"///AddProducts?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
        }
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is Product product)
            {
                try
                {
                    using var client = new HttpClient();
                    client.BaseAddress = new Uri("https://localhost:7000");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

                    var requestBody = new
                    {
                        restaurantId = _restaurantId,
                        productName = product.ProductName
                    };

                    var request = new HttpRequestMessage(HttpMethod.Delete, "/api/restaurants")
                    {
                        Content = JsonContent.Create(requestBody)
                    };

                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Başarılı", "Ürün silindi.", "Tamam");
                        await LoadCategoriesAsync(); // Listeyi güncelle
                    }
                    else
                    {
                        var msg = await response.Content.ReadAsStringAsync();
                        await DisplayAlert("Hata", $"Silinemedi: {response.StatusCode}\n{msg}", "Tamam");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Hata", ex.Message, "Tamam");
                }
            }
        }
    }
}
