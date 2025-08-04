using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class AddProducts : ContentPage, IQueryAttributable
{
    // Kategori listesi ve karþýlýk gelen int deðerleri


    private readonly Dictionary<string, int> categoryValues = new Dictionary<string, int>
    {
        { "Kebaplar", 1 },
        { "Ev Yemekleri", 2 },
        { "Çorbalar", 3 },
        { "Dönerler", 4 },
        { "Ara Sýcaklar", 5 },
        { "Sýcak Ýçecekler", 6 },
        { "Soðuk Ýçecekler", 7 },
        { "Pideler", 8 }
    };

    private int selectedCategoryId = 0; // Seçilen kategorinin ID'si
    private string _token;
    private int _restaurantId;

    public AddProducts()
    {
        InitializeComponent();
        InitializePage();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("token", out var tokenObj))
            _token = tokenObj as string;

        if (query.TryGetValue("restaurantId", out var idObj) && int.TryParse(idObj as string, out var id))
            _restaurantId = id;
    }

    private void InitializePage()
    {
        // Picker için kategorileri yükle
        LoadCategories();

        // Event handler'larý baðla
        CategoryPicker.SelectedIndexChanged += OnCategorySelected;
        SaveProductButton.Clicked += OnSaveProductClicked;
        CancelButton.Clicked += OnCancelClicked;

    }

    private void LoadCategories()
    {
        // Picker'ý temizle
        CategoryPicker.Items.Clear();

        // Kategorileri ekle
        foreach (var category in categoryValues.Keys)
        {
            CategoryPicker.Items.Add(category);
        }
    }

    private void OnCategorySelected(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        if (picker.SelectedIndex >= 0)
        {
            string selectedCategory = picker.Items[picker.SelectedIndex];
            selectedCategoryId = categoryValues[selectedCategory];

            // Debug için - konsola yazdýr
            System.Diagnostics.Debug.WriteLine($"Seçilen Kategori: {selectedCategory}, ID: {selectedCategoryId}");
        }
    }
    private async void OnBackClicked (object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///Products");
    }
    private async void OnSaveProductClicked(object sender, EventArgs e)
    {
        try
        {
            // Form validasyonu
            if (string.IsNullOrWhiteSpace(ProductNameEntry.Text))
            {
                await DisplayAlert("Hata", "Lütfen ürün adýný giriniz.", "Tamam");
                return;
            }

            if (CategoryPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Hata", "Lütfen bir kategori seçiniz.", "Tamam");
                return;
            }

            if (string.IsNullOrWhiteSpace(PriceEntry.Text) || !decimal.TryParse(PriceEntry.Text, out decimal price))
            {
                await DisplayAlert("Hata", "Lütfen geçerli bir fiyat giriniz.", "Tamam");
                return;
            }

            // Ürün bilgilerini al
            string productName = ProductNameEntry.Text.Trim();
            string description = DescriptionEditor.Text?.Trim() ?? "";

            // Burada ürünü kaydetme iþlemi yapýlacak
            // selectedCategoryId deðiþkeni 1-8 arasý deðer içeriyor
            bool saveResult = await SaveProduct(productName, selectedCategoryId, price, description);

            if (saveResult)
            {
                await DisplayAlert("Baþarýlý", "Ürün baþarýyla kaydedildi.", "Tamam");
                await ClearForm();
                await Navigation.PopAsync(); // Geri dön
            }
            else
            {
                await DisplayAlert("Hata", "Ürün kaydedilirken bir hata oluþtu.", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Beklenmeyen bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    private async Task<bool> SaveProduct(string name, int categoryId, decimal price, string description)
    {
        try
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7000");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var requestBody = new
            {
                restaurantId = _restaurantId,
                productName = name,
                productCategoryId = categoryId,
                productPrice = price,
                productDescription = description
            };

            var response = await client.PostAsJsonAsync("/api/products", requestBody);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"API Hatasý: {response.StatusCode} - {error}");
                return false;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ürün kaydetme hatasý: {ex.Message}");
            return false;
        }
    }

    private async Task ClearForm()
    {
        ProductNameEntry.Text = "";
        CategoryPicker.SelectedIndex = -1;
        PriceEntry.Text = "";
        DescriptionEditor.Text = "";
        selectedCategoryId = 0;
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlert("Onay", "Deðiþiklikler kaydedilmeyecek. Devam etmek istiyor musunuz?", "Evet", "Hayýr");
        if (result)
        {
            await Navigation.PopAsync();
        }
    }


    // Kategori ID'sini dýþarýdan almak için property
    public int SelectedCategoryId => selectedCategoryId;

    // Kategori adýný ID'den almak için method
    public string GetCategoryNameById(int id)
    {
        return categoryValues.FirstOrDefault(x => x.Value == id).Key ?? "Bilinmeyen";
    }
}