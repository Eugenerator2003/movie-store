using Bogus;
using MovieStore.WebApp.Models.Details;
using MovieStore.WebApp.Services.Contexts;
using MovieStore.WebApp.Services.TrailerResources;

namespace MovieStore.WebApp.Services.Generators
{
    public class TrailerGenerator : BaseGenerator<Trailer>
    {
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
            var clipFaker = CreateFaker();
            var transitionFaker = CreateFaker();
            var clips = new Clip[context.ClipCount];
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i] = new Clip()
                {
                    Name = clipFaker.Random.ArrayElement(clipSamples),
                    Transition = transitionFaker.Random.ArrayElement(context.Filters),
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
            var soundFaker = CreateFaker();
            var sounds = new Sound[context.SoundCount];
            for(int i = 0; i < sounds.Length; i++)
            {
                sounds[i] = new Sound()
                {
                    Name = soundFaker.Random.ArrayElement(sfxSamples),
                    StartedAt =  (float)Math.Round(soundFaker.Random.Float(0, context.Duration), 1),
                };
            }
            return sounds;
        }
    }
}
