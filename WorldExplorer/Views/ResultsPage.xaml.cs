using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class ResultsPage : ContentPage
    {
        private List<QuizResult> _results =
            new List<QuizResult>();

        private bool _isLoading = false;

        public ResultsPage()
        {
            InitializeComponent();

            ModePicker.ItemsSource = new List<string>
            {
                "All quizzes",
                "Guess the Flag",
                "Capital Challenge"
            };

            ModePicker.SelectedIndex = 0;
        }


        // Refresh results whenever the page opens

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadResultsAsync();
        }


        // Load saved quiz results

        private async Task LoadResultsAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;

                ModePicker.IsEnabled = false;

                StatusLabel.Text = "Loading results...";

                _results =
                    await QuizResultsService.LoadResultsAsync();

                ApplyFilters();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                _results = new List<QuizResult>();

                ResetStatistics();

                ResultsList.ItemsSource = _results;

                StatusLabel.Text =
                    "Unable to load quiz results.";
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;

                ModePicker.IsEnabled = true;

                _isLoading = false;
            }
        }


        // Filter results by quiz mode

        private void ApplyFilters()
        {
            IEnumerable<QuizResult> filteredResults =
                _results;

            string selectedMode =
                ModePicker.SelectedItem as string
                ?? "All quizzes";

            switch (selectedMode)
            {
                case "Guess the Flag":

                    filteredResults = filteredResults
                        .Where(result =>
                            result.Mode == "flags");

                    break;

                case "Capital Challenge":

                    filteredResults = filteredResults
                        .Where(result =>
                            result.Mode == "capitals");

                    break;
            }

            var results = filteredResults
                .OrderByDescending(result =>
                    result.CompletedAt)
                .ToList();

            ResultsList.ItemsSource = results;

            UpdateStatistics(results);
        }


        // Calculate quiz statistics

        private void UpdateStatistics(
            List<QuizResult> results)
        {
            if (results.Count == 0)
            {
                ResetStatistics();

                StatusLabel.Text =
                    "No quiz results yet. Play a quiz to get started!";

                return;
            }

            // Total number of completed games

            int gamesPlayed = results.Count;

            // Highest percentage achieved

            double bestScore = results
                .Max(result => result.Percentage);

            // Average percentage across all games

            double averageScore = results
                .Average(result => result.Percentage);

            // Total correct answers

            int correctAnswers = results
                .Sum(result => result.Score);

            // Total questions answered

            int totalQuestions = results
                .Sum(result => result.TotalQuestions);


            // Update statistics cards

            GamesPlayedLabel.Text =
                gamesPlayed.ToString();

            BestScoreLabel.Text =
                $"{bestScore:F0}%";

            AverageScoreLabel.Text =
                $"{averageScore:F1}%";

            CorrectAnswersLabel.Text =
                $"{correctAnswers} / {totalQuestions}";


            // Update performance progress bar

            PerformanceBar.Progress =
                averageScore / 100;


            // Display performance feedback

            if (averageScore >= 90)
            {
                PerformanceLabel.Text =
                    "Excellent! Your geography knowledge is impressive.";
            }
            else if (averageScore >= 70)
            {
                PerformanceLabel.Text =
                    "Great job! Keep improving your knowledge.";
            }
            else if (averageScore >= 50)
            {
                PerformanceLabel.Text =
                    "Good progress! Keep practising.";
            }
            else
            {
                PerformanceLabel.Text =
                    "Keep exploring and try another challenge!";
            }


            // Display number of saved results

            StatusLabel.Text = gamesPlayed == 1
                ? "1 completed quiz"
                : $"{gamesPlayed} completed quizzes";
        }


        // Reset statistics when no results exist

        private void ResetStatistics()
        {
            GamesPlayedLabel.Text = "0";

            BestScoreLabel.Text = "0%";

            AverageScoreLabel.Text = "0%";

            CorrectAnswersLabel.Text = "0 / 0";

            PerformanceBar.Progress = 0;

            PerformanceLabel.Text =
                "Complete a quiz to see your progress.";
        }


        // Update statistics when the filter changes

        private void ModePicker_Changed(
            object sender, EventArgs e)
        {
            if (!_isLoading)
            {
                ApplyFilters();
            }
        }
    }
}