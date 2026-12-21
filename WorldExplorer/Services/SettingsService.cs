using System.Diagnostics;
using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services
{
    public static class SettingsService
    {
        private static readonly string _filePath =
            Path.Combine(
                FileSystem.AppDataDirectory,
                "settings.json");

        public static AppSettings Current { get; private set; }
            = new AppSettings();


        // Load saved settings when the application starts

        public static void LoadSettings()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Current = new AppSettings();
                    return;
                }

                string json =
                    File.ReadAllText(_filePath);

                Current =
                    JsonSerializer.Deserialize<AppSettings>(json)
                    ?? new AppSettings();

                ValidateSettings();
            }
            catch (Exception ex) when (
                ex is JsonException ||
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                Debug.WriteLine(ex.Message);

                Current = new AppSettings();
            }
        }


        // Validate loaded settings

        private static void ValidateSettings()
        {
            if (Current.Theme != "System" &&
                Current.Theme != "Light" &&
                Current.Theme != "Dark")
            {
                Current.Theme = "System";
            }

            if (Current.QuestionCount != 5 &&
                Current.QuestionCount != 10 &&
                Current.QuestionCount != 15 &&
                Current.QuestionCount != 20)
            {
                Current.QuestionCount = 10;
            }

            if (Current.DefaultSort != "Name A-Z" &&
                Current.DefaultSort != "Name Z-A" &&
                Current.DefaultSort != "Population" &&
                Current.DefaultSort != "Area")
            {
                Current.DefaultSort = "Name A-Z";
            }

            if (string.IsNullOrWhiteSpace(Current.DefaultRegion))
            {
                Current.DefaultRegion = "All regions";
            }
        }


        // Save settings to local JSON storage

        public static async Task SaveSettingsAsync(
            AppSettings settings)
        {
            string json = JsonSerializer.Serialize(
                settings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            string temporaryPath = _filePath + ".tmp";

            await File.WriteAllTextAsync(
                temporaryPath, json);

            File.Move(temporaryPath, _filePath, true);

            Current = settings;

            ApplyTheme();
        }


        // Apply the selected application theme

        public static void ApplyTheme()
        {
            if (Application.Current == null)
                return;

            switch (Current.Theme)
            {
                case "Light":

                    Application.Current.UserAppTheme =
                        AppTheme.Light;

                    break;

                case "Dark":

                    Application.Current.UserAppTheme =
                        AppTheme.Dark;

                    break;

                default:

                    Application.Current.UserAppTheme =
                        AppTheme.Unspecified;

                    break;
            }
        }
    }
}