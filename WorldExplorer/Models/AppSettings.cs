namespace WorldExplorer.Models
{
    public class AppSettings
    {
        public string Theme { get; set; } = "System";

        public int QuestionCount { get; set; } = 10;

        public string DefaultSort { get; set; } = "Name A-Z";

        public string DefaultRegion { get; set; } = "All regions";
    }
}