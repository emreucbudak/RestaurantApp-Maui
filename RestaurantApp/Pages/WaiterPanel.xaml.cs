namespace RestaurantApp.Pages;

public partial class WaiterPanel : ContentPage
{
	public WaiterPanel() => InitializeComponent();
	
	private async void OnButtonClickedForMenu(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///Menu");
	}
    private async void OnDesksClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///Desks");
	}
    private async void OnUnConfirmedOrdersButtons(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///WaiterUnConfirmedOrders");
    }

    private async void OnCreateOrderButton(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///CreateOrder");
    }
    private async void OnOrderButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///WaiterOrders");
    }

}
