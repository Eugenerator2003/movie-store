using Bogus;
using Bogus.Bson;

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

        public BaseGenerator(string locale, int seed = 1)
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
