using Bogus;
using Bogus.Bson;

namespace MovieStore.WebApp.Services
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

        protected readonly Faker<T> faker;

        private int seed;

        public BaseGenerator(string locale, int seed = 1)
        {
            faker = new Faker<T>(locale);
            SetSeed(seed);
            SetGenerationRules();
        }

        public abstract T Next();

        protected abstract void SetGenerationRules();

        private void SetSeed(int value)
        {
            faker.UseSeed(value);
            seed = value;
        }
    }
}
