using RestaurantApp.Models;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;  // namespace gerekebilir
using System.Collections.Generic;

namespace RestaurantApp.Pages;

public partial class AddWaiter : ContentPage, IQueryAttributable
{
    private string _token;
    private int _restaurantId;

    public AddWaiter()
    {
        InitializeComponent();
    }

    // Query parametrelerini yakalama metodu
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("token", out var tokenObj))
        {
            _token = tokenObj as string;
        }

        if (query.TryGetValue("restaurantId", out var restaurantIdObj))
        {
            var restaurantIdStr = restaurantIdObj as string;
            if (int.TryParse(restaurantIdStr, out var restaurantId))
            {
                _restaurantId = restaurantId;
            }
        }
    }

    private async void OnBackButton(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossPanel");
    }

    private async void OnAddWaiterClicked(object sender, EventArgs e)
    {
        // Gerekli kontroller
        if (string.IsNullOrWhiteSpace(IsimEntry.Text) ||
            string.IsNullOrWhiteSpace(SoyisimEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(SifreEntry.Text) ||
            string.IsNullOrWhiteSpace(TelefonEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen tüm alanlarý doðru doldurun.", "Tamam");
            return;
        }

        var newWaiter = new AddWaiters
        {
            Name = IsimEntry.Text,
            Surname = SoyisimEntry.Text,
            Email = EmailEntry.Text,
            Password = SifreEntry.Text,
            PhoneNumber = TelefonEntry.Text,
            WaiterWorkStatusId = 1,
            RestaurantId = _restaurantId,
            Role = "Waiter"
        };

        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await http.PostAsJsonAsync("https://localhost:7000/api/auth/register", newWaiter);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Baþarýlý", "Garson baþarýyla eklendi.", "Tamam");
                // Ýstersen sayfayý geri döndür veya temizle
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                await DisplayAlert("Hata", $"Ýstek baþarýsýz oldu: {errorContent}", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Ýstek sýrasýnda hata oluþtu: {ex.Message}", "Tamam");
        }
    }
}
