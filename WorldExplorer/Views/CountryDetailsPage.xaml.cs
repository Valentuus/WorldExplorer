
using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class CountryDetailsPage :
        ContentPage, IQueryAttributable
    {
        private Country? _country;

        private bool _isUpdatingFavourite = false;

        public CountryDetailsPage()
        {
            InitializeComponent();
        }


        // Receive the selected country

        public void ApplyQueryAttributes(
            IDictionary<string, object> query)
        {
            if (query.TryGetValue("Country", out var value)
                && value is Country country)
            {
                _country = country;

                BindingContext = country;
            }
        }


        // Check favourite status when the page opens

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_country == null || _isUpdatingFavourite)
                return;

            FavouriteButton.IsEnabled = false;

            try
            {
                bool isFavourite =
                    await FavouritesService.IsFavouriteAsync(
                        _country.CountryId);

                UpdateFavouriteButton(isFavourite);

                FavouriteButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to load favourites.",
                    "OK");
            }
        }


        // Add or remove favourite country

        private async void Favourite_Clicked(
            object sender, EventArgs e)
        {
            if (_country == null ||
                _isUpdatingFavourite ||
                !FavouriteButton.IsEnabled)
            {
                return;
            }

            _isUpdatingFavourite = true;

            FavouriteButton.IsEnabled = false;

            try
            {
                bool isFavourite =
                    await FavouritesService.ToggleFavouriteAsync(
                        _country.CountryId);

                UpdateFavouriteButton(isFavourite);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to save favourites.",
                    "OK");
            }
            finally
            {
                _isUpdatingFavourite = false;

                FavouriteButton.IsEnabled = true;
            }
        }


        // Update favourite button appearance

        private void UpdateFavouriteButton(bool isFavourite)
        {
            FavouriteButton.Text = isFavourite
                ? "♥ Remove from favourites"
                : "♡ Add to favourites";

            FavouriteButton.BackgroundColor = isFavourite
                ? Color.FromArgb("#E37498")
                : Color.FromArgb("#F4D7ED");

            FavouriteButton.TextColor = isFavourite
                ? Colors.White
                : Color.FromArgb("#9F438A");
        }


        // Return to the previous page

        private async void Back_Clicked(
            object sender, EventArgs e)
        {
            if (_isUpdatingFavourite)
                return;

            await Shell.Current.GoToAsync("..");
        }
    }
}
