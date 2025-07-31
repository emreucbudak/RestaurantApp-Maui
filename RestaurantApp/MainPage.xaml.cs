using System.Threading.Tasks;

namespace RestaurantApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage() =>   InitializeComponent();
        
        private async void OnWaiterClicked (object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///WaiterAuth");
        }
        private async void OnBossClicked (object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///BossAuth");
        }


    }
}
