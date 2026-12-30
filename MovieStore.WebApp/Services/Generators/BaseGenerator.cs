using Bogus;
using Bogus.Bson;
using MovieStore.WebApp.Services.Contexts;

namespace MovieStore.WebApp.Services.Generators
{
    public abstract class BaseGenerator<T> : IGenerator<T> where T : class
    {
        public int Seed
        {
            get => seed;
            set
            {
                SetSeed(value);
            }
        }

        protected readonly Faker faker;

        private int seed;

        protected BaseGenerator(BaseContext context, int seed = 1)
            : this(context.Locale, seed)
        {
        }

        protected BaseGenerator(string locale, int seed)
        {
            faker = new Faker(locale);
            SetSeed(seed);
        }

        public abstract T Next();

        private void SetSeed(int value)
        {
            faker.Random = new Randomizer(value);
            seed = value;
        }
    }
}
