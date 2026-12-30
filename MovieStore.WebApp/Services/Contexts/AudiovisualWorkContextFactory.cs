using MovieStore.WebApp.Services.TrailerResources;

namespace MovieStore.WebApp.Services.Contexts
{
    public class AudiovisualWorkContextFactory
    {
        private readonly StaticSfxProvider sfxProvider;

        private readonly StaticMusicProvider musicProvider;

        private readonly StaticClipsProvider clipsProvider;

        public AudiovisualWorkContextFactory(StaticSfxProvider sfxProvider, StaticMusicProvider musicProvider, StaticClipsProvider clipsProvider)
        {
            this.sfxProvider = sfxProvider;
            this.musicProvider = musicProvider;
            this.clipsProvider = clipsProvider;
        }

        public AudiovisualWorkContext Create(string locale, float reviews, float likes)
        {
            var context = new AudiovisualWorkContext()
            {
                Locale = locale,
            };
            context.SingleWorkContext.Reviews = reviews;
            context.SingleWorkContext.Likes = likes;
            context.SingleWorkContext.TrailerContext.SfxProvider = sfxProvider;
            context.SingleWorkContext.TrailerContext.ClipsProvider = clipsProvider;
            context.SingleWorkContext.TrailerContext.MusicProvider = musicProvider;
            return context;
        }
    }
}
