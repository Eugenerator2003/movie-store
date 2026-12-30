namespace MovieStore.WebApp.Services.Contexts
{
    public class SingleWorkContext : BaseContext
    {
        public float Likes { get; set; } = 0;

        public float Reviews { get; set; } = 0;

        public int DurationMin { get; set; } = 30;

        public int DurationMax { get; set; } = 180;

        public int ActorsMin { get; set; } = 1;

        public int ActorsMax { get; set; } = 5;

        public TrailerContext TrailerContext { get; set; } = new TrailerContext();
    }
}
