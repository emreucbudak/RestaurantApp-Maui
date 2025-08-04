using RestaurantApp.Models;
using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class AddDesk : ContentPage,IQueryAttributable
{
    private int _restaurantId;
    private string _token;
    public AddDesk()
	{
		InitializeComponent();
	}
    private async void OnBackButton(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossDesks");
    }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("restaurantId", out var idObj))
        {
            if (int.TryParse(idObj as string, out int restaurantId))
            {
                _restaurantId = restaurantId;
            }
        }

        if (query.TryGetValue("token", out var tokenObj))
        {
            _token = tokenObj as string;
        }

        // Burada _token ve _restaurantId kullanýlabilir artýk
    }

    private async void OnAddDesk(object sender, EventArgs e)
    {
        try
        {
            // Masa adýný al
            string deskName = MasaIsmiEntry.Text;

            if (string.IsNullOrEmpty(deskName))
            {
                await DisplayAlert("Hata", "Masa ismi boþ olamaz.", "Tamam");
                return;
            }


            var newDesk = new DeskForAdd
            {
                DeskName = deskName,
                RestaurantId = _restaurantId,
                IsFull = false
            };


            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            string url = "https://localhost:7000/api/desks"; 

            var response = await http.PostAsJsonAsync(url, newDesk);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Baþarýlý", "Masa baþarýyla eklendi.", "Tamam");

                await Shell.Current.GoToAsync("///BossDesks");
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                await DisplayAlert("Hata", $"Masa eklenemedi: {response.StatusCode}\n{error}", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
    private async void OnClearEntry(object sender, EventArgs e)
    {
        try
        {
            string deskName = MasaIsmiEntry.Text;

            if (string.IsNullOrEmpty(deskName))
            {
                await DisplayAlert("Uyarý", "Lütfen silinecek masa adýný girin.", "Tamam");
                return;
            }

            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            // deskName'i query string'e ekle
            string url = $"https://localhost:7000/api/desks?nms={Uri.EscapeDataString(deskName)}";

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(url)
                // Content yok, çünkü body göndermiyoruz
            };

            var response = await http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Baþarýlý", "Masa baþarýyla silindi.", "Tamam");
                await Shell.Current.GoToAsync("///BossDesks");
            }
            else
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                await DisplayAlert("Hata", $"Silme iþlemi baþarýsýz: {errorMsg}", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Silme iþlemi sýrasýnda bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }





}