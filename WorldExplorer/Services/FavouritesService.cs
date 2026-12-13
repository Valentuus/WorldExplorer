
using System.Text.Json;
using System.Diagnostics;

namespace WorldExplorer.Services
{
    public static class FavouritesService
    {
        private static readonly string _filePath =
            Path.Combine(FileSystem.AppDataDirectory,
                "favourites.json");

        // Load saved country IDs
        public static async Task<List<string>> LoadFavouritesAsync()
        {
            if (!File.Exists(_filePath))
                return new List<string>();

            try
            {
                string json =
                    await File.ReadAllTextAsync(_filePath);

                return JsonSerializer.Deserialize<List<string>>(json)
                    ?? new List<string>();
            }
            catch (JsonException ex)
            {
                Debug.WriteLine(ex.Message);
                return new List<string>();
            }
        }

        // Check whether a country is saved
        public static async Task<bool> IsFavouriteAsync(
            string countryId)
        {
            var favourites = await LoadFavouritesAsync();

            return favourites.Contains(countryId);
        }

        // Add or remove a country
        public static async Task<bool> ToggleFavouriteAsync(
            string countryId)
        {
            var favourites = await LoadFavouritesAsync();

            bool isFavourite;

            if (favourites.Contains(countryId))
            {
                favourites.Remove(countryId);
                isFavourite = false;
            }
            else
            {
                favourites.Add(countryId);
                isFavourite = true;
            }

            string json = JsonSerializer.Serialize(
                favourites,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            string temporaryPath = _filePath + ".tmp";

            await File.WriteAllTextAsync(temporaryPath, json);
            File.Move(temporaryPath, _filePath, true);

            return isFavourite;
        }
    }
}
