using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public class ReviewGenerator : BaseGenerator<Review>
    {
        private readonly ReviewContext context;

        public ReviewGenerator(ReviewContext context, int seed = 1) : base(context, seed)
        {
            ArgumentNullException.ThrowIfNull(context.WordService);
            this.context = context;
        }

        public override Review Next()
        {
            string text;
            if (context.Locale == "en")
            {
                text = faker.Hacker.Phrase();
            }
            else
            {
                text = context.WordService!.GetWords(faker, context.WordsMin, context.WordsMax);
            }
            return new Review()
            {
                Author = faker.Name.FullName(),
                Text = text,
            };
        }
    }
}
