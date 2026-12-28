using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Services.Generators
{
    public class TrailerGenerator : BaseGenerator<Trailer>
    {
        public TrailerGenerator(string locale, int seed = 1) : base(locale, seed)
        {
        }

        public override Trailer Next()
        {
            return new Trailer();
        }
    }
}
