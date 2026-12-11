
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class ExplorePage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private List<Country> _countries = new List<Country>();

        public ExplorePage()
        {
            InitializeComponent();
        }

        private async void LoadCountries_Clicked(
            object sender, EventArgs e)
        {
            if (LoadingIndicator.IsRunning)
                return;

            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;

                StatusLabel.Text = "Loading countries...";

                _countries =
                    await _countryService.LoadCountriesAsync();

                StatusLabel.Text =
                    $"Successfully loaded {_countries.Count} countries!\n\n" +
                    $"First country: {_countries[0].CommonName}\n" +
                    $"Capital: {_countries[0].CapitalName}";
            }
            catch (Exception ex)
            {
                StatusLabel.Text =
                    $"Unable to load countries.\n{ex.Message}";
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }
    }
}
