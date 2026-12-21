using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class SettingsPage : ContentPage
    {
        private readonly CountryService _countryService =
            new CountryService();

        private bool _isSaving = false;

        private bool _regionsLoaded = false;

        private bool _isLoadingRegions = false;

        public SettingsPage()
        {
            InitializeComponent();

            ThemePicker.ItemsSource = new List<string>
            {
                "System",
                "Light",
                "Dark"
            };

            QuestionCountPicker.ItemsSource = new List<int>
            {
                5,
                10,
                15,
                20
            };

            SortPicker.ItemsSource = new List<string>
            {
                "Name A-Z",
                "Name Z-A",
                "Population",
                "Area"
            };

            RegionPicker.ItemsSource = new List<string>
            {
                "All regions"
            };

            DisplaySettings();
        }


        // Load available regions when the page opens

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!_regionsLoaded)
            {
                await LoadRegionsAsync();
            }
        }


        // Load available regions from country data

        private async Task LoadRegionsAsync()
        {
            if (_isLoadingRegions)
                return;

            _isLoadingRegions = true;

            RegionPicker.IsEnabled = false;
            SaveButton.IsEnabled = false;
            ResetButton.IsEnabled = false;

            try
            {
                var countries =
                    await _countryService.LoadCountriesAsync();

                var regions = countries
                    .Select(country => country.Region)
                    .OfType<string>()
                    .Where(region =>
                        !string.IsNullOrWhiteSpace(region))
                    .Distinct()
                    .OrderBy(region => region)
                    .ToList();

                regions.Insert(0, "All regions");

                RegionPicker.ItemsSource = regions;

                string savedRegion =
                    SettingsService.Current.DefaultRegion;

                RegionPicker.SelectedItem =
                    regions.Contains(savedRegion)
                        ? savedRegion
                        : "All regions";

                _regionsLoaded = true;

                StatusLabel.Text = "";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text =
                    "Regions could not be loaded.";
            }
            finally
            {
                _isLoadingRegions = false;

                RegionPicker.IsEnabled = _regionsLoaded;

                SaveButton.IsEnabled = true;
                ResetButton.IsEnabled = true;
            }
        }


        // Display current saved settings

        private void DisplaySettings()
        {
            var settings = SettingsService.Current;

            ThemePicker.SelectedItem =
                settings.Theme;

            QuestionCountPicker.SelectedItem =
                settings.QuestionCount;

            SortPicker.SelectedItem =
                settings.DefaultSort;

            RegionPicker.SelectedItem =
                settings.DefaultRegion;

            if (RegionPicker.SelectedIndex < 0)
            {
                RegionPicker.SelectedIndex = 0;
            }
        }


        // Save selected settings

        private async void Save_Clicked(
            object sender, EventArgs e)
        {
            if (_isSaving || _isLoadingRegions)
                return;

            AppSettings settings = new AppSettings
            {
                Theme =
                    ThemePicker.SelectedItem as string
                    ?? "System",

                QuestionCount =
                    QuestionCountPicker.SelectedItem is int count
                        ? count
                        : 10,

                DefaultSort =
                    SortPicker.SelectedItem as string
                    ?? "Name A-Z",

                DefaultRegion = _regionsLoaded
                    ? RegionPicker.SelectedItem as string
                        ?? "All regions"
                    : SettingsService.Current.DefaultRegion
            };

            await SaveSettingsAsync(settings);
        }


        // Save settings and update the interface

        private async Task SaveSettingsAsync(
            AppSettings settings)
        {
            if (_isSaving)
                return;

            _isSaving = true;

            SaveButton.IsEnabled = false;
            ResetButton.IsEnabled = false;

            try
            {
                await SettingsService.SaveSettingsAsync(
                    settings);

                DisplaySettings();

                StatusLabel.Text =
                    "Settings saved successfully!";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text = "";

                await DisplayAlertAsync(
                    "Error",
                    "Unable to save settings.",
                    "OK");
            }
            finally
            {
                _isSaving = false;

                SaveButton.IsEnabled = true;
                ResetButton.IsEnabled = true;
            }
        }


        // Restore default settings

        private async void Reset_Clicked(
            object sender, EventArgs e)
        {
            if (_isSaving || _isLoadingRegions)
                return;

            bool confirm = await DisplayAlertAsync(
                "Reset settings",
                "Do you want to restore the default settings?",
                "Reset",
                "Cancel");

            if (!confirm)
                return;

            await SaveSettingsAsync(new AppSettings());
        }
        // Select a custom profile picture

        private async void ChooseImage_Clicked(
            object? sender, EventArgs e)
        {
            ChooseImageButton.IsEnabled = false;
            RemoveImageButton.IsEnabled = false;

            try
            {
                bool selected =
                    await ProfileImageService.PickImageAsync();

                if (selected)
                {
                    await DisplayAlertAsync(
                        "Profile picture",
                        "Your profile picture has been updated.",
                        "OK");
                }
            }
            catch (OperationCanceledException)
            {
                // The user cancelled the file picker
            }
            catch (InvalidDataException ex)
            {
                await DisplayAlertAsync(
                    "Invalid image",
                    ex.Message,
                    "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to select or save the image.",
                    "OK");
            }
            finally
            {
                ChooseImageButton.IsEnabled = true;
                RemoveImageButton.IsEnabled = true;
            }
        }


        // Remove the saved profile picture

        private async void RemoveImage_Clicked(
            object? sender, EventArgs e)
        {
            if (!ProfileImageService.HasImage())
            {
                await DisplayAlertAsync(
                    "Profile picture",
                    "You have not selected a profile picture yet.",
                    "OK");

                return;
            }

            bool confirm = await DisplayAlertAsync(
                "Remove photo",
                "Do you want to remove your profile picture?",
                "Remove",
                "Cancel");

            if (!confirm)
                return;

            try
            {
                ProfileImageService.RemoveImage();

                await DisplayAlertAsync(
                    "Profile picture",
                    "Your profile picture has been removed.",
                    "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to remove the profile picture.",
                    "OK");
            }
        }
    }
}