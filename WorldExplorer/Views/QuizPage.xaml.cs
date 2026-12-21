
using System.Diagnostics;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views
{
    public partial class QuizPage :
        ContentPage, IQueryAttributable
    {
        private readonly CountryService _countryService =
            new CountryService();

        private readonly QuizService _quizService =
            new QuizService();

        private List<QuizQuestion> _questions =
            new List<QuizQuestion>();

        private readonly Button[] _answerButtons;

        private string _mode = "flags";

        private int _currentIndex = 0;
        private int _score = 0;

        private int QuestionCount =>
            SettingsService.Current.QuestionCount;

        private bool _hasStarted = false;
        private bool _answered = false;
        private bool _isBusy = false;

        public QuizPage()
        {
            InitializeComponent();

            _answerButtons = new Button[]
            {
                AnswerButton1,
                AnswerButton2,
                AnswerButton3,
                AnswerButton4
            };
        }

        public void ApplyQueryAttributes(
            IDictionary<string, object> query)
        {
            if (query.TryGetValue("mode", out var value)
                && value is string mode)
            {
                _mode = mode == "capitals"
                    ? "capitals"
                    : "flags";
            }
        }



        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!_hasStarted)
            {
                _hasStarted = true;

                await StartQuizAsync();
            }
        }


        private async Task StartQuizAsync()
        {
            if (_isBusy)
                return;

            _isBusy = true;

            _score = 0;
            _currentIndex = 0;
            _answered = false;

            _questions.Clear();

            QuizPanel.IsVisible = false;
            ResultPanel.IsVisible = false;
            RetryButton.IsVisible = false;

            QuizTitle.Text = _mode == "flags"
                ? "Guess the Flag"
                : "Capital Challenge";

            try
            {
                SetLoading(true);

                StatusLabel.Text = "Preparing your quiz...";
                StatusLabel.IsVisible = true;

                var countries =
                    await _countryService.LoadCountriesAsync();

                _questions = _quizService.GenerateQuestions(
                    countries,
                    _mode,
                    QuestionCount);

                await ShowQuestionAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text =
                    "Unable to prepare the quiz. Please try again.";

                StatusLabel.IsVisible = true;
                RetryButton.IsVisible = true;
            }
            finally
            {
                SetLoading(false);

                _isBusy = false;
            }
        }


        private async Task ShowQuestionAsync()
        {
            _isBusy = true;
            _answered = false;

            QuizPanel.IsVisible = false;
            FeedbackLabel.IsVisible = false;
            NextButton.IsVisible = false;
            RetryButton.IsVisible = false;
            StatusLabel.IsVisible = false;

            FlagImage.Source = null;
            FlagImage.IsVisible = false;

            try
            {
                QuizQuestion question =
                    _questions[_currentIndex];

                QuestionNumberLabel.Text =
                    $"Question {_currentIndex + 1} of {_questions.Count}";

                ScoreLabel.Text = $"Score: {_score}";

                QuizProgress.Progress =
                    (double)(_currentIndex + 1) /
                    _questions.Count;

                QuestionLabel.Text =
                    question.QuestionText;


                if (_mode == "flags")
                {
                    SetLoading(true);

                    StatusLabel.Text = "Loading flag...";
                    StatusLabel.IsVisible = true;

                    byte[] imageBytes =
                        await _quizService.LoadFlagAsync(
                            question.FlagUrl);

                    FlagImage.Source =
                        ImageSource.FromStream(() =>
                            new MemoryStream(imageBytes));

                    FlagImage.IsVisible = true;
                }


                for (int i = 0; i < _answerButtons.Length; i++)
                {
                    _answerButtons[i].Text =
                        question.Options[i];

                    _answerButtons[i].BackgroundColor =
                        Color.FromArgb("#E7DFFF");

                    _answerButtons[i].TextColor =
                        Color.FromArgb("#382D69");
                }

                StatusLabel.IsVisible = false;
                QuizPanel.IsVisible = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                StatusLabel.Text = _mode == "flags"
                    ? "Unable to load the flag. Check your connection and try again."
                    : "Unable to display the question. Please try again.";

                StatusLabel.IsVisible = true;
                RetryButton.IsVisible = true;
            }
            finally
            {
                SetLoading(false);

                _isBusy = false;
            }
        }


        private void Answer_Clicked(
            object sender, EventArgs e)
        {
            if (_answered || _isBusy)
                return;

            if (sender is not Button selectedButton)
                return;

            _answered = true;

            QuizQuestion question =
                _questions[_currentIndex];

            bool isCorrect =
                selectedButton.Text == question.CorrectAnswer;

            if (isCorrect)
            {
                _score++;

                FeedbackLabel.Text = "Correct!";

                FeedbackLabel.TextColor =
                    Color.FromArgb("#4E9D63");
            }
            else
            {
                selectedButton.BackgroundColor =
                    Color.FromArgb("#C94A55");

                selectedButton.TextColor = Colors.White;

                FeedbackLabel.Text =
                    $"Correct answer: {question.CorrectAnswer}";

                FeedbackLabel.TextColor =
                    Color.FromArgb("#E37480");
            }


            foreach (Button button in _answerButtons)
            {
                if (button.Text == question.CorrectAnswer)
                {
                    button.BackgroundColor =
                        Color.FromArgb("#367740");

                    button.TextColor = Colors.White;
                }
            }

            ScoreLabel.Text = $"Score: {_score}";

            FeedbackLabel.IsVisible = true;

            NextButton.Text =
                _currentIndex == _questions.Count - 1
                    ? "See results"
                    : "Next question";

            NextButton.IsVisible = true;
        }

        private async void Next_Clicked(
            object sender, EventArgs e)
        {
            if (!_answered || _isBusy)
                return;

            _answered = false;

            NextButton.IsVisible = false;

            _currentIndex++;

            if (_currentIndex >= _questions.Count)
            {
                await FinishQuizAsync();
                return;
            }

            await ShowQuestionAsync();
        }


        // Display and save final quiz results

        private async Task FinishQuizAsync()
        {
            if (_isBusy)
                return;

            _isBusy = true;

            QuizPanel.IsVisible = false;

            FlagImage.Source = null;

            double percentage =
                (double)_score / _questions.Count * 100;

            FinalScoreLabel.Text =
                $"{_score} / {_questions.Count}";

            PercentageLabel.Text =
                $"{percentage:F0}%";

            if (percentage == 100)
            {
                ResultMessageLabel.Text =
                    "Perfect score! Excellent work!";
            }
            else if (percentage >= 70)
            {
                ResultMessageLabel.Text =
                    "Great job! Keep it up!";
            }
            else if (percentage >= 40)
            {
                ResultMessageLabel.Text =
                    "Well done! Keep practising.";
            }
            else
            {
                ResultMessageLabel.Text =
                    "Keep exploring and try again!";
            }

            try
            {
                SetLoading(true);

                QuizResult result = new QuizResult
                {
                    Mode = _mode,
                    Score = _score,
                    TotalQuestions = _questions.Count,
                    CompletedAt = DateTimeOffset.Now
                };

                await QuizResultsService.SaveResultAsync(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

                await DisplayAlertAsync(
                    "Storage error",
                    "Your quiz is complete, but the result could not be saved.",
                    "OK");
            }
            finally
            {
                SetLoading(false);

                ResultPanel.IsVisible = true;

                _isBusy = false;
            }
        }


        private void SetLoading(bool isLoading)
        {
            LoadingIndicator.IsRunning = isLoading;
            LoadingIndicator.IsVisible = isLoading;
        }


        private async void Retry_Clicked(
            object sender, EventArgs e)
        {
            if (_isBusy)
                return;

            if (_questions.Count == 0)
            {
                await StartQuizAsync();
            }
            else
            {
                await ShowQuestionAsync();
            }
        }



        private async void PlayAgain_Clicked(
            object sender, EventArgs e)
        {
            await StartQuizAsync();
        }


        private async void Back_Clicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }


        private async void PlayPage_Clicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//PlayPage");
        }
    }
}
