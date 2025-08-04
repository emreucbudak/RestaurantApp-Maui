using RestaurantApp.Models;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RestaurantApp.Pages;

public partial class WaitersList : ContentPage, IQueryAttributable
{
    private int _restaurantId;
    private string _token;
    public ObservableCollection<Waiter> Waiters { get; set; } = new ObservableCollection<Waiter>();

    public WaitersList()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("restaurantId", out var restaurantIdObj))
        {
            var restaurantIdStr = restaurantIdObj as string;
            if (int.TryParse(restaurantIdStr, out var restaurantId))
            {
                _restaurantId = restaurantId;
            }
        }

        if (query.TryGetValue("token", out var tokenObj))
        {
            _token = tokenObj as string;
        }

        if (!string.IsNullOrEmpty(_token) && _restaurantId != 0)
        {
            _ = LoadWaitersAsync();
        }
    }

    // OnAppearing içinden veri yükleme kaldýrýldý
    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Boþ býrakabilir veya baþka iþleri yapabilirsin
    }

    private async Task LoadWaitersAsync()
    {
        try
        {
            using var http = new HttpClient();

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

            var url = $"https://localhost:7000/api/Waiters?restaurantId={_restaurantId}";

            var waiters = await http.GetFromJsonAsync<List<Waiter>>(url);

            Waiters.Clear();

            if (waiters != null)
            {
                foreach (var w in waiters)
                    Waiters.Add(w);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Veri yüklenirken hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossPanel");
    }
    private async void OnAddWaiter(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_token) || _restaurantId == 0)
        {
            await DisplayAlert("Hata", "Gerekli bilgiler eksik!", "Tamam");
            return;
        }

        // Query parametrelerini URL'ye ekle, token URL encode edilmeli
        string url = $"///AddWaiter?restaurantId={_restaurantId}&token={Uri.EscapeDataString(_token)}";

        await Shell.Current.GoToAsync(url);
    }

}

