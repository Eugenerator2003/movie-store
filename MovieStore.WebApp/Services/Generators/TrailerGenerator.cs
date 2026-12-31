using Bogus;
using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.TrailerResources;
using System.Diagnostics;

namespace MovieStore.WebApp.Services.Generators
{
    public class TrailerGenerator : BaseGenerator<Trailer>
    {
        private readonly TrailerContext context;

        private readonly string[] clipSamples;

        private readonly string[] musicSamples;

        private readonly string[] sfxSamples;

        private readonly string[] fonts;

        public TrailerGenerator(TrailerContext context, int seed = 1) : base(context, seed)
        {
            this.context = context;
            clipSamples = context.ClipsProvider.GetNames();
            musicSamples = context.MusicProvider.GetNames();
            sfxSamples = context.SfxProvider.GetNames();
            fonts = context.Fonts;
        }

        public override Trailer Next()
        {
            return new Trailer()
            {
                Clips = GetClips(),
                ColorCorrection = GetColorCorrection(),
                Music = GetMusic(),
                Sounds = GetSounds(),
                Font = GetFont()
            };
        }

        private Clip[] GetClips()
        {
            var clips = new Clip[context.ClipCount];
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i] = new Clip()
                {
                    Name = faker.Random.ArrayElement(clipSamples),
                    Transition = faker.Random.ArrayElement(context.Transitions),
                };
            }
            return clips;
        }

        private string GetColorCorrection()
        {
            return faker.Random.ArrayElement(context.Filters);
        }

        private string GetMusic()
        {
            return faker.Random.ArrayElement(musicSamples);
        }

        private Sound[] GetSounds()
        {
            var sounds = new Sound[context.SoundCount];
            for (int i = 0; i < sounds.Length; i++)
            {
                sounds[i] = new Sound()
                {
                    Name = faker.Random.ArrayElement(sfxSamples),
                    StartedAt = (float)Math.Round(faker.Random.Float(0, context.Duration), 1),
                };
            }
            return sounds;
        }

        private string GetFont()
        {
            return faker.Random.ArrayElement(fonts);
        }
    }
}
