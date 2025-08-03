namespace RestaurantApp.Pages;

public partial class BossMenu : ContentPage
{
	public BossMenu()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        // Navigation Stack'ten bir önceki sayfaya dön
        await Shell.Current.GoToAsync("///BossPanel");
    }
}