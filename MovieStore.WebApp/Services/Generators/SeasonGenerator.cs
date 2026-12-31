using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class SeasonGenerator : BaseGenerator<Season>
    {
        private readonly SingleWorkInformationGenerator workGenerator;

        private readonly SeasonContext context;

        public SeasonGenerator(SeasonContext context,  int seed = 1) : base(context, seed)
        {
            ArgumentNullException.ThrowIfNull(context.WordService);
            this.context = context;
            workGenerator = new SingleWorkInformationGenerator(context.WorkContext);
        }

        public override Season Next()
        {
            var episodes = GetEpisodes();
            return new Season()
            {
                Episodes = episodes,
                Year = faker.Random.Int(context.YearContext.YearMin, context.YearContext.YearMax)
            };
        }

        private Episode[] GetEpisodes()
        {
            workGenerator.Seed = faker.Random.Int();
            var episodesCount = faker.Random.Int(context.SeriesContext.EpisodesMin, context.SeriesContext.EpisodesMax);
            var episodes = new Episode[episodesCount];
            for (int i = 0; i < episodesCount; i++)
            {
                episodes[i] = new Episode()
                {
                    Title = context.WordService!.GetWords(faker, context.SeriesContext.TitleWordsMin, context.SeriesContext.TitleWordsMax),
                    Information = workGenerator.Next()
                };
            }
            return episodes;
        }
    }
}
