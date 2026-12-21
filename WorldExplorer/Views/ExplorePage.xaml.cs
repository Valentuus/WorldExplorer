using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class ExplorePage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private List<Country> _countries =
            new List<Country>();

        private bool _isLoading = false;
        private bool _hasLoaded = false;
        private bool _isApplyingSettings = false;
        private bool _isNavigating = false;

        private string? _lastDefaultRegion;
        private string? _lastDefaultSort;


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


        // Load countries and check for updated settings

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!_hasLoaded)
            {
                await LoadCountriesAsync();
            }
            else
            {
                ApplyDefaultSettings();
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
                    .Where(region =>
                        !string.IsNullOrWhiteSpace(region))
                    .Distinct()
                    .OrderBy(region => region)
                    .ToList();

                regions.Insert(0, "All regions");

                RegionPicker.ItemsSource = regions;

                _hasLoaded = true;

                ApplyDefaultSettings();
            }
            catch (Exception ex)
            {
                _hasLoaded = false;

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


        // Apply saved region and sorting preferences

        private void ApplyDefaultSettings()
        {
            if (!_hasLoaded)
                return;

            var settings = SettingsService.Current;

            bool regionChanged =
                _lastDefaultRegion != settings.DefaultRegion;

            bool sortChanged =
                _lastDefaultSort != settings.DefaultSort;

            if (!regionChanged && !sortChanged)
                return;

            _isApplyingSettings = true;

            try
            {
                // Apply the saved default region

                if (regionChanged)
                {
                    if (RegionPicker.ItemsSource != null &&
                        RegionPicker.ItemsSource.Contains(
                            settings.DefaultRegion))
                    {
                        RegionPicker.SelectedItem =
                            settings.DefaultRegion;
                    }
                    else
                    {
                        RegionPicker.SelectedIndex = 0;
                    }

                    _lastDefaultRegion =
                        settings.DefaultRegion;
                }


                // Apply the saved default sorting method

                if (sortChanged)
                {
                    if (SortPicker.ItemsSource != null &&
                        SortPicker.ItemsSource.Contains(
                            settings.DefaultSort))
                    {
                        SortPicker.SelectedItem =
                            settings.DefaultSort;
                    }
                    else
                    {
                        SortPicker.SelectedIndex = 0;
                    }

                    _lastDefaultSort =
                        settings.DefaultSort;
                }
            }
            finally
            {
                _isApplyingSettings = false;
            }

            ApplyFilters();
        }


        // Search, filter and sort countries

        private void ApplyFilters()
        {
            if (!_hasLoaded || _isApplyingSettings)
                return;

            IEnumerable<Country> filteredCountries =
                _countries;


            // Search

            string searchText =
                CountrySearchBar.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredCountries = filteredCountries
                    .Where(country =>
                        country.CommonName.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase));
            }


            // Region filter

            string selectedRegion =
                RegionPicker.SelectedItem as string
                ?? "All regions";

            if (selectedRegion != "All regions")
            {
                filteredCountries = filteredCountries
                    .Where(country =>
                        country.Region == selectedRegion);
            }


            // Sorting

            string sortOption =
                SortPicker.SelectedItem as string
                ?? "Name A-Z";

            switch (sortOption)
            {
                case "Name Z-A":

                    filteredCountries = filteredCountries
                        .OrderByDescending(country =>
                            country.CommonName);

                    break;

                case "Population":

                    filteredCountries = filteredCountries
                        .OrderByDescending(country =>
                            country.Population);

                    break;

                case "Area":

                    filteredCountries = filteredCountries
                        .OrderByDescending(country =>
                            country.Area);

                    break;

                default:

                    filteredCountries = filteredCountries
                        .OrderBy(country =>
                            country.CommonName);

                    break;
            }

            var result = filteredCountries.ToList();

            CountryList.ItemsSource = result;

            StatusLabel.Text = result.Count == 0
                ? "No countries found."
                : $"Showing {result.Count} of {_countries.Count} countries";
        }


        // Search event

        private void Search_TextChanged(
            object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }


        // Region and sorting events

        private void Filter_Changed(
            object? sender, EventArgs e)
        {
            ApplyFilters();
        }


        // Retry loading countries

        private async void Retry_Clicked(
            object? sender, EventArgs e)
        {
            await LoadCountriesAsync();
        }


        // Open selected country details

        private async void Country_Selected(
            object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault()
                is not Country country)
            {
                return;
            }

            CountryList.SelectedItem = null;

            if (_isNavigating)
                return;

            _isNavigating = true;

            try
            {
                var parameters =
                    new ShellNavigationQueryParameters
                    {
                        { "Country", country }
                    };

                await Shell.Current.GoToAsync(
                    nameof(CountryDetailsPage),
                    parameters);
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
    }
}