using Bogus;

namespace MovieStore.WebApp.Services
{
    public static class FakerExtensions
    {
        public static string GetTitle(this Faker faker, int wordsMin, int wordsMax)
        {
            return string.Join(" ", faker.Random.WordsArray(wordsMin, wordsMax));
        }
    }
}
