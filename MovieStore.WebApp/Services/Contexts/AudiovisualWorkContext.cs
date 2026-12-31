namespace MovieStore.WebApp.Services.Contexts
{
    public class AudiovisualWorkContext : BaseContext
    {
        public float MovieProbability { get; set; } = 0.8f;

        public SingleWorkContext SingleWorkContext { get; set; } = new SingleWorkContext();

        public SummaryContext SummaryContext { get; set; } = new SummaryContext();

        public YearContext YearContext { get; set; } = new YearContext();

        public SeriesContext SeriesContext { get; set; } = new SeriesContext();

        public override string Locale
        {
            get => base.Locale;
            set
            {
                base.Locale = value;
                YearContext.Locale = value;
                SingleWorkContext.Locale = value;
                SummaryContext.Locale = value;
                SeriesContext.Locale = value;
                SingleWorkContext.TrailerContext.Locale = value;
            }
        }

        public override FakerWordService? WordService
        {
            get => base.WordService;
            set
            {
                base.WordService = value;
                SingleWorkContext.WordService = value;
                SummaryContext.WordService = value;
                SeriesContext.WordService = value;
                SingleWorkContext.TrailerContext.WordService = value;
            }
        }
    }
}
