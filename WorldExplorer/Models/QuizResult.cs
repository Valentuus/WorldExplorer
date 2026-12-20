using System.Text.Json.Serialization;

namespace WorldExplorer.Models
{
    public class QuizResult
    {
        public string Mode { get; set; } = "";

        public int Score { get; set; }

        public int TotalQuestions { get; set; }

        public DateTimeOffset CompletedAt { get; set; }


        // Calculate the percentage of correct answers

        [JsonIgnore]
        public double Percentage =>
            TotalQuestions > 0
                ? (double)Score / TotalQuestions * 100
                : 0;


        // Display the quiz name

        [JsonIgnore]
        public string ModeName =>
            Mode == "flags"
                ? "Guess the Flag"
                : "Capital Challenge";


        // Display the final score

        [JsonIgnore]
        public string ScoreText =>
            $"{Score} / {TotalQuestions}";


        // Display the percentage

        [JsonIgnore]
        public string PercentageText =>
            $"{Percentage:F0}%";


        // Display the completion date and time

        [JsonIgnore]
        public string DateText =>
            CompletedAt.ToLocalTime()
                .ToString("dd MMM yyyy, HH:mm");
    }
}