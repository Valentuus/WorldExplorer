
using WorldExplorer.Models;

namespace WorldExplorer.Services
{
    public class QuizService
    {
        private static readonly HttpClient _httpClient =
            new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };

        public List<QuizQuestion> GenerateQuestions(
            List<Country> countries,
            string mode,
            int questionCount = 10)
        {
            if (mode != "flags" && mode != "capitals")
            {
                throw new ArgumentException("Invalid quiz mode.");
            }

            bool flagMode = mode == "flags";

            var validCountries = countries
                .Where(country => country.UnMember == true)
                .Where(country => flagMode
                    ? IsValidFlagUrl(country.FlagUrl)
                    : country.Capital != null &&
                      country.Capital.Count == 1 &&
                      !string.IsNullOrWhiteSpace(country.Capital[0]))
                .DistinctBy(country =>
                    GetAnswer(country, flagMode),
                    StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (validCountries.Count < Math.Max(4, questionCount))
            {
                throw new InvalidOperationException(
                    "Not enough countries to generate the quiz.");
            }


            var selectedCountries = validCountries
                .OrderBy(country => Random.Shared.Next())
                .Take(questionCount)
                .ToList();

            List<QuizQuestion> questions =
                new List<QuizQuestion>();

            foreach (Country country in selectedCountries)
            {
                string correctAnswer =
                    GetAnswer(country, flagMode);


                var options = validCountries
                    .Select(item => GetAnswer(item, flagMode))
                    .Where(answer => !string.Equals(
                        answer,
                        correctAnswer,
                        StringComparison.OrdinalIgnoreCase))
                    .OrderBy(answer => Random.Shared.Next())
                    .Take(3)
                    .ToList();

                options.Add(correctAnswer);


                options = options
                    .OrderBy(answer => Random.Shared.Next())
                    .ToList();

                QuizQuestion question = new QuizQuestion
                {
                    QuestionText = flagMode
                        ? "Which country does this flag belong to?"
                        : $"What is the capital of {country.CommonName}?",

                    CorrectAnswer = correctAnswer,

                    FlagUrl = flagMode
                        ? country.FlagUrl
                        : string.Empty,

                    Options = options
                };

                questions.Add(question);
            }

            return questions;
        }



        private string GetAnswer(
            Country country, bool flagMode)
        {
            return flagMode
                ? country.CommonName
                : country.CapitalName;
        }



        private bool IsValidFlagUrl(string url)
        {
            return Uri.TryCreate(
                    url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps ||
                    uri.Scheme == Uri.UriSchemeHttp);
        }



        public async Task<byte[]> LoadFlagAsync(string url)
        {
            if (!IsValidFlagUrl(url))
            {
                throw new InvalidOperationException(
                    "Invalid flag URL.");
            }

            byte[] imageBytes =
                await _httpClient.GetByteArrayAsync(url);

            if (imageBytes.Length == 0)
            {
                throw new InvalidDataException(
                    "The flag image is empty.");
            }

            return imageBytes;
        }
    }
}
