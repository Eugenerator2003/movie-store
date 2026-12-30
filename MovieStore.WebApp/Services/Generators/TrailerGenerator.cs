using Bogus;
using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.TrailerResources;
using System.Diagnostics;

namespace MovieStore.WebApp.Services.Generators
{
    public class TrailerGenerator : BaseGenerator<Trailer>
    {
        private static string GetRandomElement(Faker faker, string[] items)
        {
            var index = faker.Random.Int(0, items.Length - 1);
            return items[index];
        }

        private readonly TrailerContext context;

        private readonly string[] clipSamples;

        private readonly string[] musicSamples;

        private readonly string[] sfxSamples;

        public TrailerGenerator(TrailerContext context, int seed = 1) : base(context, seed)
        {
            this.context = context;
            clipSamples = context.ClipsProvider.GetNames();
            musicSamples = context.MusicProvider.GetNames();
            sfxSamples = context.SfxProvider.GetNames();
        }

        public override Trailer Next()
        {
            return new Trailer()
            {
                Clips = GetClips(),
                ColorCorrection = GetColorCorrection(),
                Music = GetMusic(),
                Sounds = GetSounds()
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
                    Transition = faker.Random.ArrayElement(musicSamples),
                };
            }
            return clips;
        }

        private string GetColorCorrection()
        {
            return GetRandomElement(faker, context.Filters);
        }

        private string GetMusic()
        {
            return GetRandomElement(faker, musicSamples);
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
    }
}
