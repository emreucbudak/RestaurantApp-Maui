using RestaurantApp.Models;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace RestaurantApp.Pages;

public partial class WaiterAuth : ContentPage
{
	public WaiterAuth() => InitializeComponent();
    private async void OnWaiterAuthClicked(object sender, EventArgs e)
    {
        string email = Email.Text;
        string password = Password.Text;


        var loginData = new LoginRequest()
        {
            Email = email,
            Password = password
        };

        try
        {
            using var http = new HttpClient();
            var response = await http.PostAsJsonAsync("https://localhost:7000/api/auth/login", loginData);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

                // Tarihi string yap (ISO 8601 formatý)
                string expirationString = loginResponse.Expiration.ToString("o");

                // Tüm verileri query parametre olarak ekle (encode etmeyi unutma)
                string route = $"///WaiterPanel?token={Uri.EscapeDataString(loginResponse.Token)}" +
                               $"&refreshToken={Uri.EscapeDataString(loginResponse.RefreshToken)}" +
                               $"&expiration={Uri.EscapeDataString(expirationString)}" +
                               $"&restaurantId={loginResponse.RestaurantId}" +
                               $"&userId={loginResponse.UserId}" + // burayý ekle
                               $"&email={Uri.EscapeDataString(loginData.Email)}";  // Email eklendi

                await Shell.Current.GoToAsync(route);
            }
            else
            {
                await this.DisplayAlert("Hata", "Giriþ baþarýsýz!", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await this.DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///MainPage");
    }
}