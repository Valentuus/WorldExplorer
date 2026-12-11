
using WorldExplorer.Views;

namespace WorldExplorer
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Explore_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ExplorePage");
        }

        private async void Quiz_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is string mode)
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(QuizPage)}?mode={mode}");
            }
        }

        private async void Compare_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ComparePage));
        }

        private async void Favourites_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(FavouritesPage));
        }
    }
}
