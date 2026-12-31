using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.TrailerResources;

namespace MovieStore.WebApp.Services.Contexts
{
    public class AudiovisualWorkContextFactory
    {
        private static string[] GetTrailerFilters()
        {
            return new[]
            {
                "contrast(1.15) saturate(0.85) brightness(0.95) sepia(0.08)",
                "contrast(1.28) saturate(0.60) brightness(0.94)",
                "contrast(1.08) saturate(1.15) brightness(1.02) sepia(0.22)",
                "grayscale(1) contrast(1.35) brightness(0.92)",
                "sepia(0.35) contrast(0.92) brightness(1.05) saturate(0.85)",
                "contrast(1.25) brightness(0.88) saturate(0.80)",
                "contrast(1.18) saturate(1.22) brightness(0.98)"
            };
        }

        private static string[] GetTransitions()
        {
            return new[]
            {
                "cut",
                "black",
                "white",
                "blur"
            };
        }

        private static string[] GetFonts()
        {
            return new[]
            {
                "Cinzel",
                "Cormorant Garamond",
                "Playfair Display",
                "Prata",
                "Oranienbaum",
                "Forum",
                "Bodoni Moda",
                "Didot",
                "Trajan Pro",
                "Abril Fatface"
            };
        }

        private readonly StaticSfxProvider sfxProvider;

        private readonly StaticMusicProvider musicProvider;

        private readonly StaticClipsProvider clipsProvider;

        private readonly FakerWordService fakerWordService;

        public AudiovisualWorkContextFactory(StaticSfxProvider sfxProvider, 
                                             StaticMusicProvider musicProvider, 
                                             StaticClipsProvider clipsProvider, 
                                             FakerWordService fakerWordService)
        {
            this.sfxProvider = sfxProvider;
            this.musicProvider = musicProvider;
            this.clipsProvider = clipsProvider;
            this.fakerWordService = fakerWordService;
        }

        public AudiovisualWorkContext Create(string locale, float reviews, float likes)
        {
            var context = new AudiovisualWorkContext()
            {
                Locale = locale,
                WordService = fakerWordService,
            };
            SetupSingleWorkContext(context.SingleWorkContext, reviews, likes);
            SetupTrailerGeneratorContext(context.SingleWorkContext.TrailerContext);
            return context;
        }

        private void SetupSingleWorkContext(SingleWorkContext context, float reviews, float likes)
        {
            context.Reviews = reviews;
            context.Likes = likes;
        }

        private void SetupTrailerGeneratorContext(TrailerContext context)
        {
            context.Filters = GetTrailerFilters();
            context.Transitions = GetTransitions();
            context.Fonts = GetFonts();
            context.Sounds = sfxProvider.GetNames();
            context.Clips = clipsProvider.GetNames();
            context.Musics = musicProvider.GetNames();
        }
    }
}
