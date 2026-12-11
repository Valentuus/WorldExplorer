
using System.Text.Json;
using System.Diagnostics;
using WorldExplorer.Models;

namespace WorldExplorer.Services
{
    public class CountryService
    {
        private const string ApiUrl =
            "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

        private static readonly HttpClient _httpClient = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private readonly string _cachePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "countries.json");

        public async Task<List<Country>> LoadCountriesAsync()
        {
            // Try loading countries from local storage
            if (File.Exists(_cachePath))
            {
                try
                {
                    string cachedJson =
                        await File.ReadAllTextAsync(_cachePath);

                    var cachedCountries =
                        JsonSerializer.Deserialize<List<Country>>(cachedJson);

                    if (cachedCountries != null &&
                        cachedCountries.Count > 0)
                    {
                        return cachedCountries;
                    }
                }
                catch (Exception ex) when (
                    ex is JsonException ||
                    ex is IOException ||
                    ex is UnauthorizedAccessException)
                {
                    Debug.WriteLine(
                        $"Cache loading failed: {ex.Message}");
                }
            }

            // Download countries from the API
            string json = await _httpClient.GetStringAsync(ApiUrl);

            // Convert JSON into C# objects
            var countries =
                JsonSerializer.Deserialize<List<Country>>(json);

            if (countries == null || countries.Count == 0)
            {
                throw new InvalidDataException(
                    "No country data was found.");
            }

            // Save data for future offline use
            try
            {
                await File.WriteAllTextAsync(_cachePath, json);
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                Debug.WriteLine(
                    $"Cache saving failed: {ex.Message}");
            }

            return countries;
        }
    }
}
