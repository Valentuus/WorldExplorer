
using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class ExplorePage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private List<Country> _countries = new List<Country>();

        private bool _isLoading = false;
        private bool _hasLoaded = false;

        public ExplorePage()
        {
            InitializeComponent();

            RegionPicker.ItemsSource = new List<string>
            {
                "All regions"
            };

            SortPicker.ItemsSource = new List<string>
            {
                "Name A-Z",
                "Name Z-A",
                "Population",
                "Area"
            };

            RegionPicker.SelectedIndex = 0;
            SortPicker.SelectedIndex = 0;
        }


        // Load countries when the page opens

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!_hasLoaded)
            {
                await LoadCountriesAsync();
            }
        }


        // Download or load cached countries

        private async Task LoadCountriesAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;

                RetryButton.IsVisible = false;

                StatusLabel.Text = "Loading countries...";

                _countries =
                    await _countryService.LoadCountriesAsync();

                // Create region filters from country data

                var regions = _countries
                    .Select(country => country.Region)
                    .OfType<string>()
                    .Where(region => !string.IsNullOrWhiteSpace(region))
                    .Distinct()
                    .OrderBy(region => region)
                    .ToList();

                regions.Insert(0, "All regions");

                RegionPicker.ItemsSource = regions;
                RegionPicker.SelectedIndex = 0;

                _hasLoaded = true;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                StatusLabel.Text =
                    "Unable to load countries. Check your connection.";

                RetryButton.IsVisible = true;

                Debug.WriteLine(ex.Message);
            }
            finally
            {
                _isLoading = false;

                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }


        // Search, filter and sort countries

        private void ApplyFilters()
        {
            if (!_hasLoaded)
                return;

            IEnumerable<Country> filteredCountries = _countries;

            // Search

            string searchText =
                CountrySearchBar.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredCountries = filteredCountries.Where(country =>
                    country.CommonName.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Region filter

            string selectedRegion =
                RegionPicker.SelectedItem as string ?? "All regions";

            if (selectedRegion != "All regions")
            {
                filteredCountries = filteredCountries.Where(country =>
                    country.Region == selectedRegion);
            }

            // Sorting

            string sortOption =
                SortPicker.SelectedItem as string ?? "Name A-Z";

            switch (sortOption)
            {
                case "Name Z-A":
                    filteredCountries = filteredCountries
                        .OrderByDescending(country => country.CommonName);
                    break;

                case "Population":
                    filteredCountries = filteredCountries
                        .OrderByDescending(country => country.Population);
                    break;

                case "Area":
                    filteredCountries = filteredCountries
                        .OrderByDescending(country => country.Area);
                    break;

                default:
                    filteredCountries = filteredCountries
                        .OrderBy(country => country.CommonName);
                    break;
            }

            var result = filteredCountries.ToList();

            CountryList.ItemsSource = result;

            StatusLabel.Text = result.Count == 0
                ? "No countries found."
                : $"Showing {result.Count} of {_countries.Count} countries";
        }


        // Event handlers

        private void Search_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(
            object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void Retry_Clicked(
            object sender, EventArgs e)
        {
            await LoadCountriesAsync();
        }


        // Open selected country details

        private async void Country_Selected(
            object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault()
                is not Country country)
            {
                return;
            }

            CountryList.SelectedItem = null;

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
        }
    }
}
