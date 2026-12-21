using WorldExplorer.Views;

namespace WorldExplorer
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(CountryDetailsPage),
                typeof(CountryDetailsPage));

            Routing.RegisterRoute(
                nameof(FavouritesPage),
                typeof(FavouritesPage));

            Routing.RegisterRoute(
                nameof(ComparePage),
                typeof(ComparePage));

            Routing.RegisterRoute(
                nameof(QuizPage),
                typeof(QuizPage));
        }
    }
}