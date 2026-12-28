using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services
{
    public class SummaryGenerator : BaseGenerator<Summary>
    {
        private readonly SummaryContext context;

        public SummaryGenerator(string locale, SummaryContext context, int seed = 1) : base(locale, seed)
        {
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
                Title = string.Join(" ", faker.Random.WordsArray(context.TitleWordsMin, context.TitleWordsMax)),
            };
            return summary;
        }
    }
}
