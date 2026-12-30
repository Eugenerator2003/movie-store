using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.Generators;

namespace MovieStore.WebApp.Services
{
    public class MovieService
    {
        private readonly AudiovisualWorkContextFactory contextFactory;

        public MovieService(AudiovisualWorkContextFactory contextFactory)
        {
            this.contextFactory = contextFactory;
        }

        public List<AudiovisualWork> GetTitles(GetTitlesParameter param)
        {
            var context = contextFactory.Create(param.Locale, param.Reviews, param.Likes);
            var generator = new AudiovisualWorkGenerator(context);
            var titles = new List<AudiovisualWork>();
            for(int i = 0; i < param.PageSize; i++)
            {
                var offset = (param.Page - 1) * param.PageSize + i;
                var localSeed = SeedOperations.Combine(param.Seed, offset);
                generator.Seed = localSeed;
                var title = generator.Next();
                title.Index = offset + 1;
                titles.Add(title);
            }
            return titles;
        }
    }
}
