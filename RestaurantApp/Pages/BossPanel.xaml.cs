namespace RestaurantApp.Pages;

public partial class BossPanel : ContentPage
{
	public BossPanel() => InitializeComponent();
	private async void OnWaiterClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///WaiterDashboard");
	}


}