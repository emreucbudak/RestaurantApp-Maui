namespace RestaurantApp.Pages;

public partial class BossPanel : ContentPage
{
	public BossPanel() => InitializeComponent();
	private async void OnWaiterClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///WaitersList");
	}
    private async void OnDesksClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossDesks");
    }
    private async void OnOrderButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///Orders");
    }
    private async void OnUnConfirmedOrdersButtons(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///UnConfirmedOrders");
    }
    private async void OnGetAllProducts(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///Products");
    }
    private async void GetMenuForBoss(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///BossMenu");
    }


}
