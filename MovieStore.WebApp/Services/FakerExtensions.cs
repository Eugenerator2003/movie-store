using Bogus;

namespace MovieStore.WebApp.Services
{
    public static class FakerExtensions
    {
        public static string GetWords(this Faker faker, int wordsMin, int wordsMax, string[]? dataset = null)
        {
            var wordCount = faker.Random.Int(wordsMin, wordsMax + 1);
            string[] words;
            if (dataset != null)
            {
                words = faker.Random.ArrayElements(dataset, wordCount);
            }
            else
            {
                words = faker.Random.WordsArray(wordCount);
            }
            words[0] = char.ToUpperInvariant(words[0][0]) + words[0].Remove(0, 1);
            return string.Join(" ", words);
        }
    }
}
