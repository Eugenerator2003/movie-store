namespace MovieStore.WebApp.Models.Details
{
    public class Trailer
    {
        public Clip[] Clips { get; set; } = Array.Empty<Clip>();

        public string ColorCorrection { get; set; } = string.Empty;

        public string Music { get; set; } = string.Empty;

        public Sound[] Sounds { get; set; } = Array.Empty<Sound>();

        public string Font { get; set; } = string.Empty;
    }
}
