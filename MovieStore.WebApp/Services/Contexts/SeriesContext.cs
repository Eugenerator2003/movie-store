namespace MovieStore.WebApp.Services.Contexts
{
    public class SeriesContext : BaseContext
    {
        public int SeasonsMin { get; set; } = 1;

        public int SeasonsMax { get; set; } = 8;

        public int EpisodesMin { get; set; } = 2;

        public int EpisodesMax { get; set; } = 10;

        public int TitleWordsMin { get; set; } = 1;

        public int TitleWordsMax { get; set; } = 5;
    }
}
