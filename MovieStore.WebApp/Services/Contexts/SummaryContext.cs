namespace MovieStore.WebApp.Services.Contexts
{
    public class SummaryContext : BaseContext
    {
        public int[] Ratings { get; set; } = [6, 9, 12, 14, 16, 18];

        public int TitleWordsMin { get; set; } = 1;

        public int TitleWordsMax { get; set; } = 10;
    }
}
