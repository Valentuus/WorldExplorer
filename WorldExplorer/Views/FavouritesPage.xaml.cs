
using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class FavouritesPage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private bool _isLoading = false;
        private bool _isNavigating = false;

        public FavouritesPage()
        {
            InitializeComponent();
        }


        // Refresh favourites whenever the page opens

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadFavouritesAsync();
        }


        // Load favourite countries from local storage

        private async Task LoadFavouritesAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;

                StatusLabel.Text = "Loading favourites...";

                var favouriteIds =
                    await FavouritesService.LoadFavouritesAsync();

                // Display an empty list if no countries are saved

                if (favouriteIds.Count == 0)
                {
                    FavouritesList.ItemsSource =
                        new List<Country>();

                    StatusLabel.Text =
                        "You have not added any favourites yet.";

                    return;
                }

                // Load all countries

                var countries =
                    await _countryService.LoadCountriesAsync();

                // Select saved countries and sort alphabetically

                var favourites = countries
                    .Where(country =>
                        favouriteIds.Contains(country.CountryId))
                    .OrderBy(country => country.CommonName)
                    .ToList();

                FavouritesList.ItemsSource = favourites;

                StatusLabel.Text = favourites.Count == 1
                    ? "1 saved country"
                    : $"{favourites.Count} saved countries";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text =
                    "Unable to load favourites. Please try again.";
            }
            finally
            {
                _isLoading = false;

                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }


        // Open selected country

        private async void Country_Selected(
            object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault()
                is not Country country)
            {
                return;
            }

            FavouritesList.SelectedItem = null;

            if (_isNavigating)
                return;

            _isNavigating = true;

            try
            {
                var parameters = new ShellNavigationQueryParameters
                {
                    { "Country", country }
                };

                await Shell.Current.GoToAsync(
                    nameof(CountryDetailsPage), parameters);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to open country details.",
                    "OK");
            }
            finally
            {
                _isNavigating = false;
            }
        }


        // Return to the previous page

        private async void Back_Clicked(
            object sender, EventArgs e)
        {
            if (_isNavigating)
                return;

            await Shell.Current.GoToAsync("..");
        }
    }
}
