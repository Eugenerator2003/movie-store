namespace MovieStore.WebApp.Services.Contexts
{
    public class ReviewContext : BaseContext
    {
        public int WordsMin { get; set; } = 1;

        public int WordsMax { get; set; } = 30;
    }
}
