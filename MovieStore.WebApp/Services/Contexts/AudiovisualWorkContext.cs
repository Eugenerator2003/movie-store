namespace MovieStore.WebApp.Services.Contexts
{
    public class AudiovisualWorkContext
    {
        public float MovieProbability { get; set; } = 0.8f;

        public string Locale { get; set; } = string.Empty;

        public SingleWorkGenerationContext SingleWorkContext { get; set; } = new SingleWorkGenerationContext();

        public SummaryContext SummaryContext { get; set; } = new SummaryContext();

        public YearContext YearContext { get; set; } = new YearContext();

        public SeriesContext SeriesContext { get; set; } = new SeriesContext();
    }
}
