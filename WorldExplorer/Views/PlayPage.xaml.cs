using System.Diagnostics;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class PlayPage : ContentPage
    {
        private bool _isNavigating = false;

        public PlayPage()
        {
            InitializeComponent();
        }


        // Update question count from application settings

        protected override void OnAppearing()
        {
            base.OnAppearing();

            int questionCount =
                SettingsService.Current.QuestionCount;

            FlagQuestionCountLabel.Text =
                $"{questionCount} questions • 4 options";

            CapitalQuestionCountLabel.Text =
                $"{questionCount} questions • 4 options";
        }


        // Start the selected quiz

        private async void Quiz_Clicked(
            object sender, EventArgs e)
        {
            if (_isNavigating)
                return;

            if (sender is not Button button ||
                button.CommandParameter is not string mode)
            {
                return;
            }

            _isNavigating = true;

            try
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(QuizPage)}?mode={mode}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Error",
                    "Unable to start the quiz.",
                    "OK");
            }
            finally
            {
                _isNavigating = false;
            }
        }
    }
}