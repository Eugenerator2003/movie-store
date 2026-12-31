using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class AudiovisualWorkGenerator : BaseGenerator<AudiovisualWork>
    {
        private readonly AudiovisualWorkContext context;

        private readonly SummaryGenerator summaryGenerator;

        private readonly SingleWorkInformationGenerator workGenerator;

        private readonly SeasonGenerator seasonGenerator;

        public AudiovisualWorkGenerator(AudiovisualWorkContext context, int seed = 1) : base(context, seed)
        {
            this.context = context;
            summaryGenerator = new SummaryGenerator(context.SummaryContext);
            workGenerator = new SingleWorkInformationGenerator(context.SingleWorkContext);
            seasonGenerator = new SeasonGenerator(new SeasonContext()
            {
                Locale = context.Locale,
                SeriesContext = context.SeriesContext,
                YearContext = context.YearContext,
                WorkContext = context.SingleWorkContext,
                WordService = context.WordService,
            });
        }

        public override AudiovisualWork Next()
        {
            bool isMovie = faker.Random.Bool(context.MovieProbability);
            summaryGenerator.Seed = faker.Random.Int();
            AudiovisualWork work = isMovie ? GenerateMovie() : GenerateSeries();
            return work;
        }

        private Movie GenerateMovie()
        {
            workGenerator.Seed = faker.Random.Int();
            return new Movie()
            {
                Summary = summaryGenerator.Next(),
                WorkInformation = workGenerator.Next(),
                Year = faker.Random.Int(context.YearContext.YearMin, context.YearContext.YearMax)
            };
        }

        private Series GenerateSeries()
        {
            seasonGenerator.Seed = faker.Random.Int();
            var count = faker.Random.Int(context.SeriesContext.SeasonsMin, context.SeriesContext.SeasonsMax);
            var seasons = new Season[count];
            for(int i = 0; i < count; i++)
            {
                seasons[i] = seasonGenerator.Next();
            }
            return new Series()
            {
                Summary = summaryGenerator.Next(),
                Seasons = seasons
            };
        }
    }
}
