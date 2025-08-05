
using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class BossPanel : ContentPage, IQueryAttributable
{
	public BossPanel() => InitializeComponent();
    private string _token;
    private string _refreshToken;
    private DateTime _expiration;
    private int _restaurantId;
    private string _email;









    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("token", out var tokenObj))
        {
            _token = tokenObj as string;
        }

        if (query.TryGetValue("refreshToken", out var refreshObj))
        {
            _refreshToken = refreshObj as string;
        }

        if (query.TryGetValue("expiration", out var expObj))
        {
            var expirationStr = expObj as string;
            if (DateTime.TryParse(expirationStr, null, System.Globalization.DateTimeStyles.RoundtripKind, out var expiration))
            {
                _expiration = expiration;
            }
        }

        if (query.TryGetValue("restaurantId", out var restaurantIdObj))
        {
            var restaurantIdStr = restaurantIdObj as string;
            if (int.TryParse(restaurantIdStr, out var restaurantId))
            {
                _restaurantId = restaurantId;
            }
        }

        if (query.TryGetValue("email", out var emailObj))
        {
            _email = emailObj as string;
        }

        // Label'lara tek seferde ata

    }
    private async void OnLeaveClicked(object sender, EventArgs e)
    {
        string email = _email; // Email giriþinin olduðu Entry kontrolü adý

        var revokeData = new
        {
            Email = email
        };

        try
        {
            using var http = new HttpClient();

            var response = await http.PostAsJsonAsync("https://localhost:7000/api/auth/revoke", revokeData);

            if (response.IsSuccessStatusCode)
            {
                // Baþarýlýysa BossMenu sayfasýna git
                await Shell.Current.GoToAsync("///MainPage");
            }
            else
            {
                await this.DisplayAlert("Hata", "Ýstek baþarýsýz oldu!", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await this.DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
    private async void OnWaiterClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token))
        {
            await DisplayAlert("Hata", "Token bilgisi bulunamadý!", "Tamam");
            return;
        }

        await Shell.Current.GoToAsync($"///WaitersList?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
    }

    private async void OnDesksClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token))
        {
            await DisplayAlert("Hata", "Token bilgisi bulunamadý!", "Tamam");
            return;
        }

        await Shell.Current.GoToAsync($"///BossDesks?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
    }
    private async void OnGetAllProducts(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token))
        {
            await DisplayAlert("Hata", "Token bilgisi bulunamadý!", "Tamam");
            return;
        }

        await Shell.Current.GoToAsync($"///Products?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
    }
    private async void OnOrderButtonClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token))
        {
            await DisplayAlert("Hata", "Token bilgisi bulunamadý!", "Tamam");
            return;
        }

        await Shell.Current.GoToAsync($"///Orders?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
    }
    private async void OnUnConfirmedOrdersButtons(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token))
        {
            await DisplayAlert("Hata", "Token bilgisi bulunamadý!", "Tamam");
            return;
        }

        await Shell.Current.GoToAsync($"///UnConfirmedOrders?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}");
    }
}
