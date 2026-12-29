using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.Generators;

namespace MovieStore.WebApp.Services
{
    public class MovieService
    {
        public MovieService()
        {
        
        }

        public List<AudiovisualWork> GetTitles(GetTitlesParameter param)
        {
            var context = new AudiovisualWorkContext()
            {
                Locale = param.Locale,
            };
            context.SingleWorkContext.Reviews = param.Reviews;
            context.SingleWorkContext.Likes = param.Likes;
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
