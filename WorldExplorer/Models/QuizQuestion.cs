namespace WorldExplorer.Models
{
    public class QuizQuestion
    {
        public string QuestionText { get; set; } = "";

        public string CorrectAnswer { get; set; } = "";

        public string FlagUrl { get; set; } = "";

        public List<string> Options { get; set; } =
            new List<string>();
    }
}
