namespace RestaurantApp.Pages;

public partial class WaitersList : ContentPage
{
	public WaitersList()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        // Navigation Stack'ten bir önceki sayfaya dön
        await Shell.Current.GoToAsync("///BossPanel");
    }
}