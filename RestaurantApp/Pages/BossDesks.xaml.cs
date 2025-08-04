using Microsoft.Maui.Controls.Shapes;
using RestaurantApp.Models;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace RestaurantApp.Pages;

public partial class BossDesks : ContentPage, IQueryAttributable
{
    private int _restaurantId;
    private string _token;

    public BossDesks()
    {
        InitializeComponent();
    }

    // ApplyQueryAttributes artýk async Task döner
    public async Task ApplyQueryAttributesAsync(IDictionary<string, object> query)
    {
        if (query.TryGetValue("restaurantId", out var idObj))
        {
            string idStr = idObj as string;
            if (int.TryParse(idStr, out int restaurantId))
            {
                _restaurantId = restaurantId;
            }
        }

        if (query.TryGetValue("token", out var tokenObj))
        {
            _token = tokenObj as string;
        }

        if (_restaurantId != 0 && !string.IsNullOrEmpty(_token))
        {
            await LoadDesksAsync(_restaurantId, _token);
        }
    }

    // IQueryAttributable interface zorunluluðu: asenkron olmayan ApplyQueryAttributes
    // O yüzden hem async ApplyQueryAttributesAsync hem de standart ApplyQueryAttributes yazýyoruz.
    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Asenkron metodu çaðýrmak için Task.Run ya da _ = ile fire and forget yapabiliriz:
        _ = ApplyQueryAttributesAsync(query);
    }

    private async Task LoadDesksAsync(int restaurantId, string token)
    {
        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Masalarý çek
            string desksUrl = $"https://localhost:7000/api/desks?restaurantId={restaurantId}";
            var desks = await http.GetFromJsonAsync<List<Desk>>(desksUrl);

            // Sipariþleri çek
            string ordersUrl = $"https://localhost:7000/api/orders?restaurantId={restaurantId}";
            var orders = await http.GetFromJsonAsync<List<OrderViewModelForPage>>(ordersUrl);

            if (desks != null && desks.Any())
            {
                // Her masa için durum güncelle
                foreach (var desk in desks)
                {
                    bool isFull = orders != null && orders.Any(o => o.DeskName == desk.DeskName);
                    if (desk.IsFull != isFull)
                    {
                        // PUT ile masa durumunu güncelle
                        var payload = new
                        {
                            DeskName = desk.DeskName,
                            IsFull = isFull,
                            RestaurantId = restaurantId
                        };
                        await http.PutAsJsonAsync("https://localhost:7000/api/desks", payload);
                        desk.IsFull = isFull; // Lokalde de güncelle
                    }
                }

                // Grid'i doldur
                DesksGrid.Children.Clear();
                DesksGrid.RowDefinitions.Clear();
                DesksGrid.ColumnDefinitions.Clear();

                int columns = 3;
                int rows = (int)Math.Ceiling((double)desks.Count / columns);

                for (int r = 0; r < rows; r++)
                    DesksGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                for (int c = 0; c < columns; c++)
                    DesksGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

                for (int i = 0; i < desks.Count; i++)
                {
                    var desk = desks[i];
                    int row = i / columns;
                    int col = i % columns;

                    var border = new Border
                    {
                        BackgroundColor = desk.IsFull ? Color.Parse("#FF6347") : Color.Parse("#32CD32"),
                        StrokeThickness = 0,
                        Padding = 20,
                        HeightRequest = 80,
                        StrokeShape = new RoundRectangle { CornerRadius = 12 }
                    };

                    var label = new Label
                    {
                        Text = desk.DeskName,
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Colors.White,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    };

                    border.Content = label;

                    DesksGrid.Add(border, col, row);
                }
            }
            else
            {
                await DisplayAlert("Hata", "Masa verisi bulunamadý.", "Tamam");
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
    private async void OnAddButtonClicked(object sender, EventArgs e)
    {
        var parameters = new Dictionary<string, object>
    {
        { "restaurantId", _restaurantId.ToString() },
        { "token", _token }
    };

        await Shell.Current.GoToAsync("///AddDesk", parameters);
    }
}
