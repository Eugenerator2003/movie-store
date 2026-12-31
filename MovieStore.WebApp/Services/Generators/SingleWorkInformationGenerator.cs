using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class SingleWorkInformationGenerator : BaseGenerator<SingleWorkInformation>
    {
        private readonly SingleWorkContext context;
        private readonly ReviewGenerator reviewsGenerator;
        private readonly TrailerGenerator trailerGenerator;

        public SingleWorkInformationGenerator(SingleWorkContext context, int seed = 1) : base(context, seed)
        {
            ArgumentNullException.ThrowIfNull(context.WordService);
            this.context = context;
            var reviewContext = new ReviewContext()
            {
                Locale = context.Locale,
                WordService = context.WordService,
            };
            reviewsGenerator = new ReviewGenerator(reviewContext);
            trailerGenerator = new TrailerGenerator(context.TrailerContext);
        }

        public override SingleWorkInformation Next()
        {
            reviewsGenerator.Seed = faker.Random.Int();
            trailerGenerator.Seed = faker.Random.Int();
            var information = new SingleWorkInformation()
            {
                Director = faker.Name.FullName(),
                Duration = faker.Random.Int(context.DurationMin, context.DurationMax),
                Actors = faker.Make(faker.Random.Int(context.ActorsMin, context.ActorsMax), () => faker.Name.FullName()).ToArray(),
                Reviews = GetReviews(GetCount(context.Reviews)),
                Likes = GetCount(context.Likes),
                Trailer = trailerGenerator.Next(),
            };
            return information;
        }

        private int GetCount(float value)
        {
            int count = (int)Math.Truncate(value);
            count += faker.Random.Bool(value - count) ? 1 : 0;
            return count;
        }

        private Review[] GetReviews(int count)
        {
            var reviews = new Review[count];
            for (int i = 0; i < count; i++)
            {
                reviews[i] = reviewsGenerator.Next();
            }
            return reviews;
        }
    }
}
