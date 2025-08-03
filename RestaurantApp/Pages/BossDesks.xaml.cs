namespace RestaurantApp.Pages;

public partial class BossDesks : ContentPage
{
	public BossDesks()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        // Navigation Stack'ten bir önceki sayfaya dön
        await Shell.Current.GoToAsync("///BossPanel");
    }
}