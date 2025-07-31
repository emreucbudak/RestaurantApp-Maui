using System.Threading.Tasks;

namespace RestaurantApp.Pages;

public partial class WaiterAuth : ContentPage
{
	public WaiterAuth() => InitializeComponent();

    private async void OnWaiterAuthClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///WaiterPanel");
    }
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///MainPage");
    }
}