using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class SummaryGenerator : BaseGenerator<Summary>
    {
        private readonly SummaryContext context;

        public SummaryGenerator(SummaryContext context, int seed = 1) : base(context, seed)
        {
            ArgumentNullException.ThrowIfNull(context.WordService);
            this.context = context;
        }

        public override Summary Next()
        {
            var summary = new Summary()
            {
                Slogan = faker.Company.CatchPhrase(),
                Country = faker.Address.Country(),
                Genre = faker.Random.ArrayElement(Enum.GetValues<Genre>()),
                Rating = faker.Random.ArrayElement(context.Ratings),
                Title = context.WordService!.GetWords(faker, context.TitleWordsMin, context.TitleWordsMax)
            };
            return summary;
        }
    }
}
