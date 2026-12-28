using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Generators;

namespace MovieStore.WebApp.Services
{
    public class MovieService
    {
        private readonly AudiovisualWorkGenerator generator;

        public MovieService(AudiovisualWorkGenerator generator)
        {
            this.generator = generator;
        }

        public List<AudiovisualWork> GetTitles(long seed, int page, int pageSize)
        {
            var titles = new List<AudiovisualWork>();
            for(int i = 0; i < pageSize; i++)
            {
                var offset = (page - 1) * pageSize + i;
                var localSeed = SeedOperations.Combine(seed, offset);
                generator.Seed = localSeed;
                var title = generator.Next();
                title.Index = offset + 1;
                titles.Add(title);
            }
            return titles;
        }
    }
}
