namespace MovieStore.WebApp.Services.Contexts
{
    public class SeasonContext : BaseContext
    {
        public SingleWorkContext WorkContext { get; set; } = new SingleWorkContext();

        public SeriesContext SeriesContext { get; set; } = new SeriesContext();

        public YearContext YearContext { get; set; } = new YearContext();
    }
}
