using Bogus;
using MovieStore.WebApp.Services.Datasets;

namespace MovieStore.WebApp.Services
{
    public class FakerWordService
    {
        private readonly FrenchWordsDataset french;

        public FakerWordService(FrenchWordsDataset french)
        {
            this.french = french;
        }

        public string GetWords(Faker faker, int wordsMin, int wordsMax)
        {
            var dataset = GetDataset(faker);
            return faker.GetWords(wordsMin, wordsMax, dataset?.GetWords());
        }

        private IWordsDataset? GetDataset(Faker faker)
        {
            var locale = faker.Locale;
            switch (locale)
            {
                case "en":
                    return GetDefault();
                case "fr":
                    return french;
                default:
                    return GetDefault();
            }
        }

        private IWordsDataset? GetDefault()
        {
            return null;
        }
    }
}
