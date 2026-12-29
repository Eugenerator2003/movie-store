using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class SeasonGenerator : BaseGenerator<Season>
    {
        private readonly SeriesContext seriesContext;

        private readonly YearContext yearContext;

        private readonly SingleWorkInformationGenerator workGenerator;

        public SeasonGenerator(string locale, SingleWorkGenerationContext workContext, SeriesContext seriesContext, YearContext yearContext,  int seed = 1) : base(locale, seed)
        {
            this.seriesContext = seriesContext;
            this.yearContext = yearContext;
            workGenerator = new SingleWorkInformationGenerator(locale, workContext);
        }

        public override Season Next()
        {
            workGenerator.Seed = faker.Random.Int();
            var episodesCount = faker.Random.Int(seriesContext.EpisodesMin, seriesContext.EpisodesMax);
            var episodes = new Episode[episodesCount];
            for(int i = 0; i < episodesCount; i++)
            {
                episodes[i] = new Episode()
                {
                    Title = faker.GetTitle(seriesContext.TitleWordsMin, seriesContext.TitleWordsMax),
                    Information = workGenerator.Next()
                };
            }
            return new Season()
            {
                Episodes = episodes,
                Year = faker.Random.Int(yearContext.YearMin, yearContext.YearMax)
            };
        }
    }
}
