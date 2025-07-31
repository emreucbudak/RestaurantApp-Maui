namespace RestaurantApp.Pages;

public partial class WaiterPanel : ContentPage
{
	public WaiterPanel()
	{
		InitializeComponent();
	}
	private async void OnButtonClickedForMenu(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///Menu");
	}
}