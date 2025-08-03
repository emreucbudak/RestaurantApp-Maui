namespace RestaurantApp.Pages;

public partial class WaiterUnConfirmedOrders : ContentPage
{
	public WaiterUnConfirmedOrders()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        // Navigation Stack'ten bir önceki sayfaya dön
        await Shell.Current.GoToAsync("///WaiterPanel");
    }
}