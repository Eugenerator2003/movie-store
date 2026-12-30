namespace MovieStore.WebApp.Services.Contexts
{
    public class SeasonContext : BaseContext
    {
        public SingleWorkGenerationContext WorkContext { get; set; } = new SingleWorkGenerationContext();

        public SeriesContext SeriesContext { get; set; } = new SeriesContext();

        public YearContext YearContext { get; set; } = new YearContext();
    }
}
