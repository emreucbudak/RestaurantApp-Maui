using System.Threading.Tasks;

namespace RestaurantApp.Pages;

public partial class BossAuth : ContentPage
{
	public BossAuth() => InitializeComponent();
	private async void OnBossAuthSuccess(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///BossPanel");
	}
	private async void OnBackButtonClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///MainPage");
	}
}