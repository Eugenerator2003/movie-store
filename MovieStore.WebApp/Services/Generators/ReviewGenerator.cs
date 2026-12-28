using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Services.Generators
{
    public class ReviewGenerator : BaseGenerator<Review>
    {
        public ReviewGenerator(string locale, int seed = 1) : base(locale, seed)
        {
        }

        public override Review Next()
        {
            return new Review()
            {
                Author = faker.Name.FullName(),
                Text = faker.Hacker.Phrase(),
            };
        }
    }
}
