using RestaurantApp.Models;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Web;

namespace RestaurantApp.Pages;

public partial class Orders : ContentPage , IQueryAttributable
{
    private string _token;
    private string _restaurantId;
    public ObservableCollection<OrderViewModelForPage> OrdersList { get; set; } = new ObservableCollection<OrderViewModelForPage>();

    public Orders()
    {

        InitializeComponent();
        BindingContext = this;
    }


    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _restaurantId = query["restaurantId"] as string;
        _token = HttpUtility.UrlDecode(query["token"] as string);

        _ = LoadOrderAsync();
    }
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossPanel");
    }
    private async Task LoadOrderAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            string url = $"https://localhost:7000/api/orders?restaurantId={_restaurantId}";
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var orders = JsonSerializer.Deserialize<List<OrderViewModelForPage>>(json);

                OrdersList.Clear();
                if (orders != null)
                {
                    foreach (var order in orders)
                        OrdersList.Add(order);
                }
            }
            else
            {
                await DisplayAlert("Hata", "Sipariþ bilgisi alýnamadý", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
    }
}
