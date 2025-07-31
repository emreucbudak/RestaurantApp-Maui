namespace RestaurantApp.Pages;

public partial class WaiterDashboard : ContentPage
{
	public WaiterDashboard()
	{
		InitializeComponent();
	}
	private async void OnBackPanel(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///BossPanel");
	}
}