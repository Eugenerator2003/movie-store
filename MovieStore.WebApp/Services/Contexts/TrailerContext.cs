using MovieStore.WebApp.Services.TrailerResources;

namespace MovieStore.WebApp.Services.Contexts
{
    public class TrailerContext : BaseContext
    {
        public int ClipCount { get; set; } = 3;

        public int SoundCount { get; set; } = 2;

        public int Duration { get; set; } = 10;

        public string[] Sounds { get; set; } = Array.Empty<string>();

        public string[] Musics { get; set; } = Array.Empty<string>();

        public string[] Clips { get; set; } = Array.Empty<string>();

        public string[] Filters { get; set; } = Array.Empty<string>();

        public string[] Transitions { get; set; } = Array.Empty<string>();

        public string[] Fonts { get; set; } = Array.Empty<string>();
    }
}
