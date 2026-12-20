using System.Diagnostics;
using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services
{
    public static class QuizResultsService
    {
        private static readonly string _filePath =
            Path.Combine(
                FileSystem.AppDataDirectory,
                "quizresults.json");

        private static readonly SemaphoreSlim _fileLock =
            new SemaphoreSlim(1, 1);


        // Load previous quiz results

        public static async Task<List<QuizResult>>
            LoadResultsAsync()
        {
            await _fileLock.WaitAsync();

            try
            {
                return await ReadResultsAsync();
            }
            finally
            {
                _fileLock.Release();
            }
        }


        // Read and validate the JSON file

        private static async Task<List<QuizResult>>
            ReadResultsAsync()
        {
            if (!File.Exists(_filePath))
            {
                return new List<QuizResult>();
            }

            try
            {
                string json =
                    await File.ReadAllTextAsync(_filePath);

                var results =
                    JsonSerializer.Deserialize<List<QuizResult>>(json);

                if (results == null)
                {
                    return new List<QuizResult>();
                }

                return results
                    .Where(result =>
                        result != null &&
                        result.TotalQuestions > 0 &&
                        result.Score >= 0 &&
                        result.Score <= result.TotalQuestions &&
                        (result.Mode == "flags" ||
                         result.Mode == "capitals"))
                    .OrderByDescending(result => result.CompletedAt)
                    .ToList();
            }
            catch (JsonException ex)
            {
                Debug.WriteLine(ex.Message);

                // Keep a backup of damaged data

                string backupPath =
                    _filePath + ".backup-" +
                    DateTime.UtcNow.Ticks;

                File.Move(_filePath, backupPath);

                return new List<QuizResult>();
            }
        }


        // Save a completed quiz

        public static async Task SaveResultAsync(
            QuizResult result)
        {
            await _fileLock.WaitAsync();

            try
            {
                var results = await ReadResultsAsync();

                results.Add(result);

                string json = JsonSerializer.Serialize(
                    results,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                string temporaryPath = _filePath + ".tmp";

                await File.WriteAllTextAsync(
                    temporaryPath, json);

                File.Move(
                    temporaryPath, _filePath, true);
            }
            finally
            {
                _fileLock.Release();
            }
        }
    }
}