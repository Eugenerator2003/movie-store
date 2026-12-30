namespace MovieStore.WebApp.Services.Contexts
{
    public class YearContext : BaseContext
    {
        public int YearMin { get; set; } = 1930;

        public int YearMax { get; set; } = 2026;
    }
}
