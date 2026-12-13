
using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class ComparePage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private List<Country> _countries = new List<Country>();

        private bool _isLoading = false;
        private bool _hasLoaded = false;

        public ComparePage()
        {
            InitializeComponent();

            FirstCountryPicker.ItemDisplayBinding =
                new Binding(nameof(Country.CommonName));

            SecondCountryPicker.ItemDisplayBinding =
                new Binding(nameof(Country.CommonName));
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


        // Load countries from the API or local cache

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

                FirstCountryPicker.IsEnabled = false;
                SecondCountryPicker.IsEnabled = false;

                StatusLabel.Text = "Loading countries...";

                _countries =
                    await _countryService.LoadCountriesAsync();

                _countries = _countries
                    .OrderBy(country => country.CommonName)
                    .ToList();

                FirstCountryPicker.ItemsSource = _countries;
                SecondCountryPicker.ItemsSource = _countries;

                FirstCountryPicker.IsEnabled = true;
                SecondCountryPicker.IsEnabled = true;

                _hasLoaded = true;

                StatusLabel.Text =
                    "Select two countries to compare.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text =
                    "Unable to load countries. Please try again.";

                RetryButton.IsVisible = true;
            }
            finally
            {
                _isLoading = false;

                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }


        // Update comparison when a country is selected

        private void CountrySelection_Changed(
            object sender, EventArgs e)
        {
            if (!_hasLoaded)
                return;

            UpdateComparison();
        }


        // Compare the selected countries

        private void UpdateComparison()
        {
            ComparisonPanel.IsVisible = false;
            ComparisonRows.Children.Clear();

            if (FirstCountryPicker.SelectedItem
                    is not Country first ||
                SecondCountryPicker.SelectedItem
                    is not Country second)
            {
                StatusLabel.Text =
                    "Select two countries to compare.";

                return;
            }

            // Prevent comparing the same country

            if (first.CountryId == second.CountryId)
            {
                StatusLabel.Text =
                    "Please select two different countries.";

                return;
            }

            StatusLabel.Text =
                $"{first.CommonName} vs {second.CommonName}";

            // Display country names and flags

            FirstCountryName.Text = first.CommonName;
            SecondCountryName.Text = second.CommonName;

            FirstFlag.Source = GetFlagSource(first);
            SecondFlag.Source = GetFlagSource(second);

            // Generate comparison cards

            AddComparisonRow(
                "Population",
                first.PopulationText,
                second.PopulationText,
                CompareValues(first.Population, second.Population));

            AddComparisonRow(
                "Area",
                first.AreaText,
                second.AreaText,
                CompareValues(first.Area, second.Area));

            AddComparisonRow(
                "Capital",
                first.CapitalName,
                second.CapitalName);

            AddComparisonRow(
                "Region",
                GetDisplayText(first.Region),
                GetDisplayText(second.Region));

            AddComparisonRow(
                "Subregion",
                GetDisplayText(first.Subregion),
                GetDisplayText(second.Subregion));

            AddComparisonRow(
                "Languages",
                first.LanguagesText,
                second.LanguagesText);

            AddComparisonRow(
                "Currencies",
                first.CurrenciesText,
                second.CurrenciesText);

            AddComparisonRow(
                "UN member",
                first.UnMemberText,
                second.UnMemberText);

            AddComparisonRow(
                "Landlocked",
                first.LandlockedText,
                second.LandlockedText);

            ComparisonPanel.IsVisible = true;
        }


        // Create a comparison card dynamically

        private void AddComparisonRow(
            string title,
            string firstValue,
            string secondValue,
            int higherValue = 0)
        {
            Label titleLabel = new Label
            {
                Text = title,
                Style = (Style)Resources["ComparisonTitle"]
            };

            Label firstLabel = new Label
            {
                Text = firstValue,

                Style = (Style)Resources[
                    higherValue == 1
                        ? "HigherValue"
                        : "ComparisonValue"]
            };

            Label secondLabel = new Label
            {
                Text = secondValue,

                Style = (Style)Resources[
                    higherValue == 2
                        ? "HigherValue"
                        : "ComparisonValue"]
            };

            Grid valuesGrid = new Grid
            {
                ColumnSpacing = 12,

                ColumnDefinitions =
                {
                    new ColumnDefinition
                    {
                        Width = GridLength.Star
                    },

                    new ColumnDefinition
                    {
                        Width = GridLength.Star
                    }
                }
            };

            Grid.SetColumn(firstLabel, 0);
            Grid.SetColumn(secondLabel, 1);

            valuesGrid.Children.Add(firstLabel);
            valuesGrid.Children.Add(secondLabel);

            VerticalStackLayout cardContent =
                new VerticalStackLayout
                {
                    Spacing = 10
                };

            cardContent.Children.Add(titleLabel);
            cardContent.Children.Add(valuesGrid);

            Border card = new Border
            {
                Style = (Style)Resources["ComparisonCard"],
                Content = cardContent
            };

            ComparisonRows.Children.Add(card);
        }


        // Determine which numerical value is higher

        private int CompareValues(
            double? first, double? second)
        {
            if (!first.HasValue || !second.HasValue)
                return 0;

            if (first.Value > second.Value)
                return 1;

            if (second.Value > first.Value)
                return 2;

            return 0;
        }


        // Handle missing country information

        private string GetDisplayText(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? "Unknown"
                : value;
        }


        // Safely create a flag image source

        private ImageSource? GetFlagSource(Country country)
        {
            if (Uri.TryCreate(
                    country.FlagUrl,
                    UriKind.Absolute,
                    out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps ||
                    uri.Scheme == Uri.UriSchemeHttp))
            {
                return ImageSource.FromUri(uri);
            }

            return null;
        }


        // Retry loading countries

        private async void Retry_Clicked(
            object sender, EventArgs e)
        {
            await LoadCountriesAsync();
        }


        // Return to the previous page

        private async void Back_Clicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
