using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class WaiterPanel : ContentPage , IQueryAttributable
{
    private string _token;
    private string _refreshToken;
    private DateTime _expiration;
    private int _restaurantId;
    private string _email;
    private int _userId;

    public WaiterPanel() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        System.Diagnostics.Debug.WriteLine("Query keys: ");

        if (query.TryGetValue("token", out var tokenObj))
            _token = tokenObj as string;

        if (query.TryGetValue("refreshToken", out var refreshObj))
            _refreshToken = refreshObj as string;

        if (query.TryGetValue("expiration", out var expObj))
        {
            var expirationStr = expObj as string;
            if (DateTime.TryParse(expirationStr, null, System.Globalization.DateTimeStyles.RoundtripKind, out var expiration))
                _expiration = expiration;
        }

        if (query.TryGetValue("restaurantId", out var restaurantIdObj))
        {
            var restaurantIdStr = restaurantIdObj as string;
            if (int.TryParse(restaurantIdStr, out var restaurantId))
                _restaurantId = restaurantId;
        }

        if (query.TryGetValue("userId", out var userIdObj))
        {
            var userIdStr = userIdObj as string;
            if (int.TryParse(userIdStr, out var userId))
                _userId = userId;
        }

        if (query.TryGetValue("email", out var emailObj))
            _email = Uri.UnescapeDataString(emailObj as string);
    }

    private async void OnButtonClickedForMenu(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///Menu");
    }

    private async void OnDesksClicked(object sender, EventArgs e)
    {
        string route = $"///Desks?token={Uri.EscapeDataString(_token)}&restaurantId={_restaurantId}&userId={_userId}";
        await Shell.Current.GoToAsync(route);
    }



    private async void OnCreateOrderButton(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///CreateOrder");
    }

    private async void OnOrderButtonClicked(object sender, EventArgs e)
    {
        string route = $"///WaiterOrders?token={Uri.EscapeDataString(_token)}&restaurantId={_restaurantId}&userId={_userId}";
        await Shell.Current.GoToAsync(route);
    }



    private async void OnLogOutButton(object sender, EventArgs e)
    {
        var revokeData = new
        {
            Email = _email
        };

        try
        {
            using var http = new HttpClient();
            var response = await http.PostAsJsonAsync("https://localhost:7000/api/auth/revoke", revokeData);

            if (response.IsSuccessStatusCode)
            {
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
    private async void OnBreakActived(object sender, EventArgs e)
    {
        // Gövde için model
        var updateData = new
        {
            Email = _email
            // Gerekirse baþka alanlar ekleyebilirsin
        };

        try
        {
            Console.WriteLine(updateData.Email);
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await http.PutAsJsonAsync("https://localhost:7000/api/Waiters/Email", updateData.Email);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Baþarýlý", "Garson durumu güncellendi.", "Tamam");
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                await DisplayAlert("Hata", errorMessage, "Tamam");

            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    
    }
    private async void OnRequestPermissionClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///TakeLeave");
    }
}
